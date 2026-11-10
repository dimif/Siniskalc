# Careers (Death Rally)

Seven saves as the game wrote them, each a stand-alone state (no order between them).

| Save | Name in the game | What it is | Used by |
|---|---|---|---|
| fresh_dimi_vagabond | `init` | A new career: the player Dimi (character Jane Honda) drives a Vagabond with no upgrades and no black-market item, 495 cash, no damage, last (rank 20) on 0 points; the leader has 100 points | `DriverSavesTests` |
| quicksave_scoti_dervish | `Quicksave Slot` | The quicksave of the player Scoti: a Dervish, 2722 cash, 30 points, rank 15 | `DriverSavesTests` |
| mimidi_shrieker_rank_8 | `del` | The player Mimidi: a Shrieker with 3 engine, 3 tires, 2 armor, 28% damage, 28053 cash, 142 points, rank 8 | `DriverSavesTests` |
| mimidi_deliverator_rank_4 | `d2` | The player Mimidi: a Deliverator with 0 engine, 2 tires, 0 armor, no damage, 9755 cash, 201 points, rank 4; Duke Nukem leads with 293 | `DriverSavesTests` |
| new_career_easy | `easy` | A new career on the easy difficulty ("Speed makes me dizzy", header byte 3 is 0): the player Easy drives a Vagabond, 495 cash, last on 0 points | `DriverSavesTests` |
| new_career_medium | `medium` | A new career on the medium difficulty ("I live to ride", header byte 3 is 1): the player Medium, otherwise as `new_career_easy` | `DriverSavesTests` |
| new_career_hard | `hard` | A new career on the hard difficulty ("Petrol in my veins", header byte 3 is 2): the player Hard, otherwise as `new_career_easy` | `DriverSavesTests` |
