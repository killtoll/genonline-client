#pragma once

#include "Common/NameKeyGenerator.h"
#include "GameLogic/Object.h"

namespace PilotGuard
{
inline bool isPilot(const Object *unit)
{
	static const NameKeyType key = NAMEKEY("PilotFindVehicleUpdate");
	return unit && unit->findUpdateModule(key) &&
		unit->getCommandSetString().compare("AmericaInfantryPilotCommandSet") == 0;
}
}
