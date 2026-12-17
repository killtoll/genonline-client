#include "Common/GlobalData.h"
#include "Common/MessageStream.h"
#include "Common/PlayerTemplate.h"
#include "Common/RandomValue.h"
#include "GameClient/MapUtil.h"
#include "GameNetwork/GameInfo.h"
#include "GameLogic/GameLogic.h"
#include "GameClient/GameClient.h"
#include <cstdio>
#include <cstdlib>
#include <cstring>

static void stageLog(const char* stage, const char *message, unsigned frame = 0)
{
    const char* path = std::getenv("KT_VIDEO_LOG");
    if (!path) return;
    if (FILE* fp = std::fopen(path,"a")) {
        std::fprintf(fp, "%lu\t%s\t%u\t%s\n", (unsigned long)GetTickCount(), stage, frame, message);
        std::fclose(fp);
    }
}

static int testFaction(const char* faction)
{
    for (int k = 0; k < ThePlayerTemplateStore->getPlayerTemplateCount(); ++k) {
        auto pt = ThePlayerTemplateStore->getNthPlayerTemplate(k);
        if (pt && !pt->getName().compareNoCase(faction)) return k;
    }
    return -1;
}

static const char *ktStartMap()
{
    char path[MAX_PATH] = {};
    const DWORD n = GetModuleFileNameA(nullptr,path,MAX_PATH);
    if (n && n < MAX_PATH) {
        const char* base = std::strrchr(path, '\\');
        if (base && !_stricmp(base + 1, "KT120Defcon.exe")) return "defcon6";
    }
    return std::getenv("KT_PLAY_HARBOR");
}

static int startOfflineSkirmish()
{
    if (!TheMapCache || !TheGameLogic || !TheCommandList) return 41;
    const char* selection = ktStartMap();
    if (!selection) return 42;
    const bool isControl = !std::strcmp(selection,"control");
    const bool isHarbor = !std::strcmp(selection,"harbor");
    const bool isDefcon = !std::strcmp(selection, "defcon6");
    if (!isControl && !isHarbor && !isDefcon) return 43;
    AsciiString target;
    if (isDefcon) target = "Maps\\Defcon6\\Defcon6.map";
    else if (isControl) target = "Maps\\Tournament Desert\\Tournament Desert.map";
    else {
        target = TheMapCache->getUserMapDir();
        target.concat("\\The World by KT - Harbor Compact\\The World by KT - Harbor Compact.map");
    }
    stageLog("request",target.str());
    const auto* md = TheMapCache->findMap(target);
    if (!md || !md->m_isMultiplayer || md->m_numPlayers < 2) {
        stageLog("map-cache-miss",target.str());
        return 44;
    }
    char info[200];
    std::snprintf(info,sizeof(info),"bytes=%u, starts=%d, extents=%.0fx%.0f, exeBits=%d, logicHz=%d, baseTicks=%d",
        (unsigned)md->m_filesize, (int)md->m_numPlayers, md->m_extent.hi.x-md->m_extent.lo.x, md->m_extent.hi.y-md->m_extent.lo.y, int(sizeof(void*)*8), int(LOGICFRAMES_PER_SECOND), int(LOGICFRAMES_PER_BASEFRAME));
    stageLog("verified-cache", info);
    if (isDefcon && (md->m_numPlayers != 6 || md->m_filesize != 228789)) return 47;
    if (isHarbor && (md->m_filesize != 8163620 || md->m_numPlayers != 8)) return 45;
    const int usa = testFaction("FactionAmerica");
    const int china = testFaction("FactionChina");
    if (usa < 0 || china < 0) {stageLog("missing-template","");return 46;}
    if (!TheSkirmishGameInfo) TheSkirmishGameInfo = NEW SkirmishGameInfo;
    SkirmishGameInfo &lobby = *TheSkirmishGameInfo;
    lobby.init();
    lobby.clearSlotList();
    lobby.setLocalIP(0);
    lobby.enterGame();
    lobby.setSlotCount(8);
    lobby.setUseStats(false);
    for (int i=0; i<2; ++i) {
        GameSlot slot;
        if (i == 0) slot.setState(SLOT_PLAYER, UnicodeString(L"KT"), 0);
        else slot.setState(SLOT_EASY_AI);
        slot.setColor(i);
        slot.setPlayerTemplate(i == 0 ? usa : china);
        slot.setStartPos(isDefcon && i == 1 ? 3 : i);
        slot.setTeamNumber(-1);
        slot.setMapAvailability(true);
        lobby.setSlot(i,slot);
    }
    lobby.setSeed(42);
    lobby.setMap(target);
    lobby.setMapCRC(md->m_CRC);
    lobby.setMapSize(md->m_filesize);
    TheWritableGlobalData->m_mapName = lobby.getMap();
    lobby.startGame(0);
    InitRandom(lobby.getSeed());
    stageLog("start-skirmish",lobby.getMap().str());
    GameMessage* msg = newInstance(GameMessage)(GameMessage::MSG_NEW_GAME);
    msg->appendIntegerArgument(GAME_SKIRMISH);
    msg->appendIntegerArgument(DIFFICULTY_NORMAL);
    msg->appendIntegerArgument(0);
    msg->appendIntegerArgument(LOGICFRAMES_PER_SECOND);
    TheCommandList->appendMessage(msg);
    TheGameEngine->execute();
    return 0;
}
