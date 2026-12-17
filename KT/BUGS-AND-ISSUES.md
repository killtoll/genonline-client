# Bugs and fixes

[All changes](../README.md) · [How they were tested](TESTING.md)

<a name="case-1"></a>

## Detecting a cloaked unit during EMP

EMP stopped the whole stealth update. A hidden unit could sit under a working scanner and stay hidden until the EMP wore off.

The fix lets ordinary cloaked units check for detectors during EMP. Other stealth timers stay paused. EMP alone still reveals nothing.

**Try it.** Disable a cloaked unit, bring a working detector into range, then move it away. The new detection should wear off while the EMP is still active. A unit that was already detected at impact keeps the existing timing advantage. Disguised units keep their own rules.

[Review the change](https://github.com/killtoll/genonline-client/commit/eb03ece7ed37aea8fca31baafd6c106e263f5d05) · [Check results](checks/stealth/) · [Back to the list](../README.md)

<a name="case-2"></a>

## Cloaked vehicles with no driver

A cloaked Listening Outpost could lose its driver and stay hidden even under a scanner. Once the vehicle became neutral, its normal stealth update stopped running.

The fix clears the active cloak, detection timer and cloak effect when a vehicle loses its driver. It keeps the ability to cloak again later.

**Try it.** Hit a cloaked Outpost with a neutron shell. Keep the empty vehicle in sight and send infantry to reclaim it. It should be visible while abandoned and able to cloak again if it meets the usual requirements.

[Review the change](https://github.com/killtoll/genonline-client/commit/420bd4b7680692b2b806969e1874dcc516906052) · [Check results](checks/stealth/) · [Back to the list](../README.md)

<a name="case-3"></a>

## Shared sight after a vehicle changes hands

If a vehicle lost its crew during USA Intelligence, part of the map could stay visible. The cleanup used the new ownership information and missed a player who had received the original view.

The fix records who received that view and removes only that grant when it expires.

**Try it.** Use Intelligence, remove the driver, then wait for Intelligence to wear off. The area should return to fog unless another source still provides sight. Repeat with a second grant active to check that it survives.

[Review the change](https://github.com/killtoll/genonline-client/commit/5dadfa2b22014f4020a00220873b07c6d3c67372) · [Check results](checks/stealth/) · [Back to the list](../README.md)

<a name="case-4"></a>

## A Ranger boarding an empty vehicle

On uneven ground a Ranger could reach a neutral Outpost without triggering a collision. The move finished, the Ranger climbed into a passenger seat and the vehicle stayed neutral.

The end of the move now checks for an empty driver seat using the same takeover rules as a normal collision.

**Try it.** Send one Ranger into a driverless Outpost on a slope. The vehicle should change owners once and the passenger seats should still be empty.

**Open case.** In a separate test with five Rangers, both passenger seats were still empty at 14 seconds. The takeover worked. This change leaves pathfinding alone. The Emperor tank used the normal collision path in testing, so that report still needs a reproduction.

[Review the change](https://github.com/killtoll/genonline-client/commit/fff82f5a45281fc03895e1c4d880de1d6156f15a) · [Check results](checks/stealth/) · [Back to the list](../README.md)

<a name="case-5"></a>

## Texture position after a reset

Some textures start partway across an image. Resetting a material put the texture back at the top left even if the settings specified a different start.

The reset now restores the saved starting offset and restarts the scrolling clock.

**Try it.** Set the starting coordinates to `(0.25, 0.75)`, change the offset, then reset. The next texture matrix should use `(0.25, 0.75)`, including when scrolling is off.

[Review the change](https://github.com/killtoll/genonline-client/commit/b4e4534c96fdbfcc042ecd8293cb25ab5c93b7df) · [Check results](checks/textures/) · [Back to the list](../README.md)

<a name="case-6"></a>

## Playing an animation backwards

A ten-frame animation could jump from frame 0 to frame 5. A negative frame number was being treated as a large positive number partway through the calculation.

The fix keeps the calculation signed until the frame fits in the animation. It keeps any leftover time for the next update.

**Try it.** Put ten frames in a 4 × 4 grid and play at −10 frames per second. Advance 100 ms from frame 0. The next frame should be 9.

[Review the change](https://github.com/killtoll/genonline-client/commit/976a30800c8408bea3db7cc61f8bec36d715a5e0) · [Check results](checks/textures/) · [Back to the list](../README.md)

<a name="case-7"></a>

## Guard with a pilot in the group

Selecting a USA pilot with a Humvee made the Guard button disappear. The menu only offered commands that every selected unit shared.

The menu now looks for a common Guard command among the other units. The cursor uses the range of a unit that can guard. The order skips pilots so they keep their previous orders.

**Try it.** Give the pilot a move order. Select the pilot and a Humvee, press **G** and choose a spot. The Humvee should guard it while the pilot keeps walking. Reverse the selection order and try the button. A pilot alone still has no Guard command.

[Review the change](https://github.com/killtoll/genonline-client/commit/c7c9bf806986905de8a617d20166e7a0a0aa7760) · [Check results](checks/guard/) · [Back to the list](../README.md)

<a name="case-8"></a>

## Quick Match stuck after pressing OK

The report described an error every few matches. Pressing **OK** closed the message but left **Cancel Matchmaking** disabled. A local test reproduced that result after a brief reconnect.

One player had everything needed to start. The other had lost a copy of that player’s public key. The ready player stopped sending just when the other needed another copy.

The ready player now sends the same public key again and retries briefly if needed. The retry belongs to the current lobby, join and match. The game still requires every expected key. If the start fails, the menu clears the pending launch and restores **Back** and **Cancel**. Old callbacks cannot start a new search’s match.

**Check it.** Interrupt one side after the exchange, reconnect, then start. Both sides should start once. Withhold the key completely and the waiting player should time out, leave once and be able to search again. An engine refusal that shows a dialog should also return control after **OK**.

**Deployment.** Update both players to cover either direction. An updated receiver cannot make an older sender repeat a missed message. The original player’s logs would be needed to confirm this was their failure.

[Review the change](https://github.com/killtoll/genonline-client/commit/0260e9436b145102730a381114ed77bd5064c054) · [Check results](checks/quickmatch/) · [Back to the list](../README.md)
