// SPDX-License-Identifier: GPL-3.0-or-later
#include <gtest/gtest.h>

#include "WW3D2/mapper.h"
#include "WW3D2/vertmaterial.h"
#include "WWLib/INI.h"

namespace
{
// Move the mapper's last tick back without advancing WW3D's global clock.
// Unsigned subtraction also exercises a tick rollover when sync time is zero.
class GridProbe : public GridTextureMapperClass
{
public:
	using GridTextureMapperClass::GridTextureMapperClass;

	unsigned int advance(unsigned int ms)
	{
		LastUsedSyncTime = WW3D::Get_Sync_Time() - ms;
		update_temporal_state();
		return CurrentFrame;
	}
};

void expectOffset(LinearOffsetTextureMapperClass *mapper, float u, float v)
{
	Vector2 current;
	mapper->Get_Current_UV_Offset(current);
	EXPECT_FLOAT_EQ(current.X, u);
	EXPECT_FLOAT_EQ(current.Y, v);
}
} // namespace

TEST(LinearMapper3622, StationaryIniOffsetSurvivesResetAndMatrixUpdate)
{
	INIClass ini;
	ASSERT_TRUE(ini.Put_Float("Map", "UOffset", 0.25f));
	ASSERT_TRUE(ini.Put_Float("Map", "VOffset", 0.75f));
	auto *mapper = NEW_REF(LinearOffsetTextureMapperClass, (ini, "Map", 0));
	expectOffset(mapper, 0.25f, 0.75f);
	auto *material = NEW_REF(VertexMaterialClass, ());
	material->Set_Mapper(mapper);
	mapper->Set_Current_UV_Offset(Vector2(0.5f, 0.5f));
	material->Reset_Mappers();
	expectOffset(mapper, 0.25f, 0.75f);
	Matrix4x4 matrix;
	mapper->Calculate_Texture_Matrix(matrix);
	EXPECT_FLOAT_EQ(matrix[0].Z, 0.25f);
	EXPECT_FLOAT_EQ(matrix[1].Z, 0.75f);
	REF_PTR_RELEASE(material);
	REF_PTR_RELEASE(mapper);
}

TEST(LinearMapper3622, ResetRestartsScrollAndRefreshesTime)
{
	auto *mapper = NEW_REF(LinearOffsetTextureMapperClass,
		(Vector2(0.25f, -0.25f), Vector2(0.5f, 0.25f), false, Vector2(1, 1), 0));
	mapper->Set_LastUsedSyncTime(WW3D::Get_Sync_Time() - 500);
	mapper->Reset();
	EXPECT_EQ(mapper->Get_LastUsedSyncTime(), WW3D::Get_Sync_Time());
	mapper->Set_LastUsedSyncTime(WW3D::Get_Sync_Time() - 1000);
	Matrix4x4 matrix;
	mapper->Calculate_Texture_Matrix(matrix);
	expectOffset(mapper, 0.25f, 0.5f);
	mapper->Reset();
	mapper->Reset();
	expectOffset(mapper, 0.5f, 0.25f);
	REF_PTR_RELEASE(mapper);
}

TEST(LinearMapper3622, ZeroOffsetStillResetsToOrigin)
{
	auto *mapper = NEW_REF(LinearOffsetTextureMapperClass,
		(Vector2(0, 0), Vector2(0, 0), false, Vector2(1, 1), 0));
	mapper->Set_Current_UV_Offset(Vector2(0.5f, 0.25f));
	mapper->Reset();
	expectOffset(mapper, 0, 0);
	REF_PTR_RELEASE(mapper);
}

TEST(LinearMapper3622, ClampedCopyRetainsOriginalOffset)
{
	auto *mapper = NEW_REF(LinearOffsetTextureMapperClass,
		(Vector2(0, 0), Vector2(-0.5f, 0.25f), true, Vector2(1, 1), 0));
	mapper->Set_Current_UV_Offset(Vector2(0.8f, 0.2f));
	auto *copy = NEW_REF(LinearOffsetTextureMapperClass, (*mapper));
	copy->Reset();
	Matrix4x4 matrix;
	copy->Calculate_Texture_Matrix(matrix);
	expectOffset(copy, -0.5f, 0.25f);
	expectOffset(mapper, 0.8f, 0.2f);
	REF_PTR_RELEASE(copy);
	REF_PTR_RELEASE(mapper);
}

TEST(GridMapper3626, TenFrameIniReversesFromZeroToNine)
{
	INIClass ini;
	ASSERT_TRUE(ini.Put_Int("Map", "Log2Width", 2));
	ASSERT_TRUE(ini.Put_Int("Map", "Last", 10));
	ASSERT_TRUE(ini.Put_Float("Map", "FPS", -10));
	auto *mapper = NEW_REF(GridProbe, (ini, "Map", 0));
	EXPECT_EQ(mapper->advance(0), 9u);
	EXPECT_EQ(mapper->advance(900), 0u);
	EXPECT_EQ(mapper->advance(100), 9u);
	Matrix4x4 matrix;
	mapper->Calculate_Texture_Matrix(matrix);
	EXPECT_FLOAT_EQ(matrix[0].Z, 0.25f);
	EXPECT_FLOAT_EQ(matrix[1].Z, 0.5f);
	REF_PTR_RELEASE(mapper);
}

TEST(GridMapper3626, ReverseSkipsWholeCyclesAndKeepsFraction)
{
	auto *mapper = NEW_REF(GridProbe, (-10.0f, 2, 10, 7, 0));
	EXPECT_EQ(mapper->advance(0), 2u);
	EXPECT_EQ(mapper->advance(2350), 9u);
	EXPECT_EQ(mapper->advance(49), 9u);
	EXPECT_EQ(mapper->advance(1), 8u);
	mapper->Reset();
	EXPECT_EQ(mapper->advance(99), 2u);
	EXPECT_EQ(mapper->advance(1), 1u);
	REF_PTR_RELEASE(mapper);
}

TEST(GridMapper3626, ForwardAndPausedPlaybackKeepOffsets)
{
	auto *mapper = NEW_REF(GridProbe, (10.0f, 2, 10, 9, 0));
	EXPECT_EQ(mapper->advance(0), 9u);
	EXPECT_EQ(mapper->advance(100), 0u);
	EXPECT_EQ(mapper->advance(2300), 3u);
	mapper->Set_Frame_Per_Second(0);
	EXPECT_EQ(mapper->advance(7777), 9u);
	REF_PTR_RELEASE(mapper);
}

TEST(GridMapper3626, DefaultGridAndSingleFrameWrap)
{
	auto *full = NEW_REF(GridProbe, (-10.0f, 2, 0, 0, 0));
	EXPECT_EQ(full->advance(1500), 0u);
	EXPECT_EQ(full->advance(100), 15u);
	REF_PTR_RELEASE(full);
	auto *single = NEW_REF(GridProbe, (-10.0f, 2, 1, 0, 0));
	EXPECT_EQ(single->advance(1700), 0u);
	REF_PTR_RELEASE(single);
}

TEST(GridMapper3626, LargeTickDeltaDoesNotChangeDirection)
{
	// 2,147,483,650 milliseconds at one frame per millisecond is an exact
	// multiple of ten frames, even though it exceeds signed 32-bit range.
	auto *mapper = NEW_REF(GridProbe, (-1000.0f, 2, 10, 0, 0));
	EXPECT_EQ(mapper->advance(2147483650u), 9u);
	REF_PTR_RELEASE(mapper);
}

TEST(GridMapper3626, AllFrameCountsInAnEightByEightGrid)
{
	for (unsigned int frames = 1; frames <= 64; ++frames) {
		for (int direction = -1; direction <= 1; ++direction) {
			auto *mapper = NEW_REF(GridProbe, (direction * 10.0f, 3, frames, 0, 0));
			int expected = direction < 0 ? static_cast<int>(frames) - 1 : 0;
			for (int step = 0; step < 130; ++step) {
				expected += direction;
				if (expected < 0) expected = static_cast<int>(frames) - 1;
				if (expected == static_cast<int>(frames)) expected = 0;
				unsigned int actual = mapper->advance(100);
				if (actual != static_cast<unsigned int>(expected)) {
					ADD_FAILURE() << "frames=" << frames << ", direction=" << direction
						<< ", step=" << step << ", expected=" << expected << ", actual=" << actual;
					REF_PTR_RELEASE(mapper);
					return;
				}
			}
			REF_PTR_RELEASE(mapper);
		}
	}
}
