HANDFUL OF JAM - SFX for Unity
All files: WAV 48 kHz / 24-bit. SFX mono, ambience stereo. One-shots peak -3 dBFS, loops peak -6 dBFS.
Music (menu + day 1-5 loops) was delivered separately.

FILE                                             | WHEN IT PLAYS | WHERE IN CODE
------------------------------------------------------------------------------------------------------------------------
amb_dispensary_loop                              | LOOP. Background room tone for the whole game scene, under the music | GameScene, all day
sfx_ui_click                                     | Menu buttons / Start | Title UI, Day end UI, Tutorial UI
sfx_belt_button_press                            | Belt speed button pressed | BeltButton.OnPressed
sfx_belt_motor_loop                              | LOOP. While belt button is held | Belt.OnButtonPressed (play) / OnButtonReleased (stop)
sfx_ing_pickup_01..03                            | Ingredient picked up (pick one at random) | DraggableObject.HandleDown (DraggableIngredient)
sfx_ing_drop_01..03                              | Ingredient released not over a target (random) | DraggableObject.OnEndDrag
sfx_ing_into_hopper                              | Ingredient dropped into the machine hopper | JamMachineBlender (IngredientDropTarget)
sfx_ing_into_bin                                 | Ingredient dropped into the bin | Bin (IngredientDropTarget)
sfx_machine_putdown                              | Jam machine dropped after dragging | JamMachine (DraggableObject.OnEndDrag)
sfx_machine_button_on                            | Any machine toggle switched on | JamMachineButton.SetIsOn(true)
sfx_machine_button_off                           | Any machine toggle switched off | JamMachineButton.SetIsOn(false)
sfx_blender_start                                | Blender starts, then go straight into the loop | JamMachine.StartBlending
sfx_blender_loop                                 | LOOP. While blending. Optional: raise pitch with currentSpeed | JamMachine.BlendingUpdate
sfx_blender_stop                                 | Blender stops (stop the loop, play this) | JamMachine.StopBlending
sfx_blend_good                                   | Stopped in the green zone | StopBlending, perfect blend
sfx_blend_bad                                    | Stopped outside the green zone | StopBlending, bad blend
sfx_heat_on                                      | Heater switched on, then go into heat loop | heaterButton.SetIsOn(true)
sfx_heat_loop                                    | LOOP. While heater is on | heaterButton.IsOn
sfx_heat_off                                     | Heater switched off (stop the loop, play this) | heaterButton.SetIsOn(false)
sfx_simmer_bubble_loop                           | Jam bubbling while simmering (short, can loop or retrigger; volume by temperature) | Simmer minigame
sfx_freeze_blast                                 | Freeze button pressed | freezerButton.SetIsOn(true)
sfx_simmer_done                                  | Simmer progress reaches green | simmerDisplay
sfx_lever_pull                                   | Dispense lever pulled | lever (JamMachineButton)
sfx_jam_pour_start                               | Jam starts pouring, then go into pour loop | Jam dispensing
sfx_jam_pour_loop                                | LOOP. While jam is pouring | Jam dispensing
sfx_jam_pour_stop                                | Pouring ends, drips | Jam dispensing
sfx_jam_splat_hand                               | Jam lands in the customer's hand | Hand + dispensing
sfx_jam_splat_bin                                | Jam poured into the bin | Jam disposing
sfx_customer_step                                | Queue moves forward: 4 steps in 1.5 s, matches DOJump (one file per move) | Customer.MoveForward / ExitQueue
sfx_customer_step_01..04                         | Optional: single steps, one per hop, instead of the file above | Customer.MoveForward
sfx_speech_bubble_pop                            | Each speech bubble appears | SpeechManager.AnimateSpeech
vox_<character>_01..03                           | Gibberish voice per speech bubble (random of 3). Characters: ominous_man, mafia, old_man, woman_mother, mysterious_girl | SpeechManager + RequestData.AssociatedCustomer
vox_burn_male_01..03 / vox_burn_female_01..03    | Customer burnt by hot jam (by customer gender) | Hand shakes / jam not in blue zone
vox_burn_<character>_01..03                      | Optional: same burn scream tuned per character | as above
sfx_pay_good                                     | Good payment | Customer paying
sfx_pay_poor                                     | Poor payment | Customer paying
sfx_day_end_bell                                 | End of shift | Day manager

LOOPS: set AudioSource.loop = true. For start/loop/stop sets: play start, then loop until the action ends, then stop the loop and play stop.
Variations (_01.._03): pick one at random each time, optionally with a tiny random pitch (0.95-1.05).
