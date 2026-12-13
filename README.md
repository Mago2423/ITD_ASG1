This game is about raising a tree to its best condition.
Game Features:
Menu Page(Clear start page)
There is a button that can take you to our website that is linked to our firebase
Then there is the sign in which brings you to the sign in scene
BGM
Button has on click sound
Sign in page(Authentication)
Inputfields - Player Name, Email, PassWord.
Error Checks for when the info in an input field does not meet the requirements like password lesser than 8 characters or password is blank.
Sign in button - allows people to sight in, on doing so, a new player ID is made in firebase and the information is stored under that player UID as a child.
Log in button - Brings you to the game scene
BGM
Buttons Has an on click sound, different types of buttons have different sounds. Typing has a bit of sound. 
Game Scene:
Log Page - There is nothing there, it is just for show

Fertilise page - Spawns a Fertiliser of your choice from 3 when you click on the corresponding Spawn Button. Each fertiliser has their own Fertilising amount which affects the tree’s soil condition.
Fertilisers are custom made and fully textured (not as well done as the watering equipment)

Watering page - Spawns a Watering Equipment of your choice from 3 when you click on the corresponding Spawn Button. Each Watering Equipment has their own Watering amount which affects the tree’s Hydration
Two of the watering equipment is locked by default. The player can earn 5 coins per day to buy them from the shop
Watering Equipment is custom made and fully textured.

Shop Page - there is the option to buy 2 watering equipment from the shop - Watering can (10 coins) and Spray bottle (5 coins). When you buy the watering equipment , the button cant be integrated again, and the fact that you have unlocked that watering equipment would be recorded on firebase as a boolean. If you cannot buy it because you dont have enough Coins, an error text will appear that tells you that you do not have enough coins.

Image Tracking - There are physical copies of the images that  you can use image tracking on when you are on phone. It spawns the prefab onto of the card. These cards are part of the promotional material as a gift that comes with the game when you get it. It shows the watering equipment and the tree of which can be used in the game on phone except for the watering equipment that is just for show
In Addition to the tree, a info world space canvas will appear with the tree that shows the tree’s soil condition and hydration in numbers and in the form of sliders so you can calculate you next watering or fertilising so that you don't overwater or overfertilise.

The tree will update and change prefabs depending on its condition. If it is withered, it will show a withered tree of that growth stage, as it grows through the days of 0-20, the tree will have 4 growth stages with 4 3d models fully textured  and 3 withered versions of the tree, also 3d and fully textured. 
Day 1-5 is seedling, Day 6-10 is Sprout, Day 11-15 is sapling, Day 15-20 is juvenile. Day 21 you end the experience with a win screen and win. In the win screen, you are shown you total score of your run which is calculated when you lose or win
The  back of the card can be used to spawn a prefab for an a watering equipment spawn point and a fertiliser spawn point. So that when you can use the cards to play the game with just the set and your phone.
In unity editor, the image tracking can track 2 of the same image and spawn 2 of the same prefab at the same time using a modified image tracking code.

The watering Equipment and fertilisers have grab xr and the player can grab them across a plan detected using plane detection when clicked on and dragged. It can then be snapped to an ancor which is placed in the tree prefab to water or fertilise the plant when on trigger enter. The way they detect it is through tags, watering equipment and fertilisers each have their own tags - “watering equipment” and “fertiliser Equipment”.

Advance day, Opens a panel to show the end of day information. It shows the tree name, tree health, tree condition, hydration, soil quality, light Exposure and how many days it has been. All of which is also in firebase.
Everyday, your hydration and soil quality will be deducted by a certain amount.
If it crosses a threshold and the tree condition for that aspact becomes poor, the tree condition will also become poor and the tree will start withering. When you wither, you lose 1 hp per day you are still withering. On the other hand if all conditions are excellent then you hp will increase by one per day. The way a tree can enter a poor condition is if you dont water your tree or you water too much, or you fertilse too much or too little. That is what the panel that shows up with the tree is for ( monitoring the levels of hydration and soil quality).

End goal: 
Your score at the end in the win screen or game over screen is determined by how good the overall condition of your tree is
