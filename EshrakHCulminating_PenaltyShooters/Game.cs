using System;
using System.Drawing;
using System.Windows.Forms;

/*
Name: Eshrak Huq
Date: June 14th, 2026
Title: Penalty Shooters: ICS3U Culminating
Purpose: Create a fun soccer game involving countries where they are put up against eachother in a penalty shootout
*/

namespace EshrakHCulminating_PenaltyShooters
{
    public partial class Game : Form
    {
        Random rand = new Random();

        // Form Variable Declaration
        static int intTargetSpeed = 8;
        static int intPhase = 1; // 1=H, 2=V, 3=Locked
        static int intHDirection = 1;
        static int intVDirection = 1;
        static string[] strAllCountries = { "Argentina", "Brazil", "Canada", "Croatia", "England", "France", "Germany", "Italy", "South Korea", "Morocco", "Portugal", "Spain" };
        static int intGKDive; // 1 = Left, 2 = Middle, 3 = Right
        static int intGKStartX;
        static string[] strTemp;
        static int[] intTemp;
        static int intRandom;
        static int intBoxChangeX;
        static int intBoxChangeY;
        static bool boolClickedBox;
        static int intGKStartY;
        static bool boolIsGoal = false;
        static int intDeltaX;
        static int intDeltaY;
        static double dblAngle;
        static double dblDistance;
        static double dblScale;
        bool boolIsPlayer;

        public Game()
        {
            InitializeComponent();
        }

        private void Game_Load(object sender, EventArgs e)
        {
            // Instantly log GK location
            intGKStartX = this.pcbGoalkeeper.Left;
            intGKStartY = this.pcbGoalkeeper.Top;

            // Set up the match
            ResetForNextMatch();
        }

        // Method to prepare the game
        public void PrepareGame()
        {
            // Setting Player Flag
            if (Program.strPlayerCountry == "Argentina")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.argentina;
            }
            else if (Program.strPlayerCountry == "Brazil")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.brazil;
            }
            else if (Program.strPlayerCountry == "Canada")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.canada;
            }
            else if (Program.strPlayerCountry == "Croatia")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.croatia;
            }
            else if (Program.strPlayerCountry == "England")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.england;
            }
            else if (Program.strPlayerCountry == "France")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.france;
            }
            else if (Program.strPlayerCountry == "Germany")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.germany;
            }
            else if (Program.strPlayerCountry == "Italy")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.italy;
            }
            else if (Program.strPlayerCountry == "South Korea")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.korea;
            }
            else if (Program.strPlayerCountry == "Morocco")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.morocco;
            }
            else if (Program.strPlayerCountry == "Portugal")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.portugal;
            }
            else if (Program.strPlayerCountry == "Spain")
            {
                this.pcbPlayerFlag.BackgroundImage = Resource1.spain;
            }

            // Generate Random Opponent (Ensuring it isnt the same as player)
            do
            {
                Program.strOpponentCountry = strAllCountries[rand.Next(strAllCountries.Length)];
            } 
            while (Program.strOpponentCountry == Program.strPlayerCountry);


            // Set Opponent Flag
            if (Program.strOpponentCountry == "Argentina")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.argentina;
            }
            else if (Program.strOpponentCountry == "Brazil")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.brazil;
            }

            else if (Program.strOpponentCountry == "Canada")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.canada;
            }

            else if (Program.strOpponentCountry == "Croatia")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.croatia;
            }
            else if (Program.strOpponentCountry == "England")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.england;
            }
            else if (Program.strOpponentCountry == "France")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.france;
            }

            else if (Program.strOpponentCountry == "Germany")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.germany;
            }
            else if (Program.strOpponentCountry == "Italy")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.italy;
            }

            else if (Program.strOpponentCountry == "South Korea")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.korea;
            }
            else if (Program.strOpponentCountry == "Morocco")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.morocco;
            }
            else if (Program.strOpponentCountry == "Portugal")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.portugal;
            }
            else if (Program.strOpponentCountry == "Spain")
            {
                this.pcbOpponentFlag.BackgroundImage = Resource1.spain;
            }

            ResetRound();
        }

        public void ResetRound()
        {
            // Setting phase (Determines how the target will move)
            intPhase = 1;

            // Enabling the target
            pcbTarget.Visible = true;

            // Reset ball position
            this.pcbGameball.Left = 380;
            this.pcbGameball.Top = 380;
            this.pcbGameball.Width = 60;
            this.pcbGameball.Height = 60;

            // Reset GK

            this.pcbGoalkeeper.BackgroundImage = Resource1.gkprep;
            this.pcbGoalkeeper.Width = 135;
            this.pcbGoalkeeper.Height = 125;
            this.pcbGoalkeeper.Left = intGKStartX;
            this.pcbGoalkeeper.Top = intGKStartY;

            // 20% Possibility of a mystery box spawning
            if (rand.Next(1,6) == 1)
            {
                this.pcbMystery.Visible = true;
                this.pcbMystery.Left = rand.Next(290, 740);
            }

            // Turning the game on (Allows player to begin aiming)
            this.tmrGame.Enabled = true;
        }

        // Timer for the target and mystery box
        private void tmrGame_Tick(object sender, EventArgs e)
        {
            // If the player uses the mystery box
            if (boolClickedBox == true)
            {
                // Increase the box's X
                intBoxChangeX++;
                
                // Increase the Y (Lowers the box)
                intBoxChangeY = BoxParabola(intBoxChangeX);     // Quadratic to create a parabolic fall

                // Moving the Mystery box
                this.pcbMystery.Left = this.pcbMystery.Left + 1;
                this.pcbMystery.Top = this.pcbMystery.Top + BoxParabola(intBoxChangeX);
            }

            // Phase 1: Moving side to side
            if (intPhase == 1)
            {
                this.pcbTarget.Left += intTargetSpeed * intHDirection; // Moving the target
                if (this.pcbTarget.Left < 0) // Changing direction if it goes too far
                {
                    intHDirection *= -1;
                }

                else if (this.pcbTarget.Left + this.pcbTarget.Width > this.Width) // Going the other side if it hits the wall
                {
                    intHDirection *= -1; 
                    this.pcbTarget.Left = this.Width - this.pcbTarget.Width;
                }
            }

            // Phase 2: Moving up and down
            else if (intPhase == 2)
            {
                this.pcbTarget.Top += intTargetSpeed * intVDirection; // Moving the  target
                if (this.pcbTarget.Top > 260) // Changing the direction if it goes too low
                {
                    intVDirection *= -1;
                    this.pcbTarget.Top = 260;
                }

                else if (this.pcbTarget.Top < 0) // Changing the direction if it goes too high
                {
                    intVDirection *= -1;
                    this.pcbTarget.Top = 0;
                }
            }
        }

        // Moved to btnShoot
        private void Game_MouseClick(object sender, MouseEventArgs e)
        {

        }

        // Moving the GK
        public void AnimateGoalkeeper()
        {
            // If the ball is aimed in the middle and the ball isn't a goal
            if (this.pcbTarget.Left >= 296 && this.pcbTarget.Left <= 475 && boolIsGoal == false)
            {

                // Don't move the keeper (Keep in middle position)
                this.pcbGoalkeeper.BackgroundImage = Resource1.gkprep;
                this.pcbGoalkeeper.Width = 135;
                this.pcbGoalkeeper.Height = 125;
                this.pcbGoalkeeper.Left = intGKStartX;
                this.pcbGoalkeeper.Top = intGKStartY;
            }

            else
            {
                // If keeper dives left
                if (intGKDive == 1) 
                {
                    // Move the keeper left and switch the picture box to diving left
                    this.pcbGoalkeeper.BackgroundImage = Resource1.gklowleft;
                    this.pcbGoalkeeper.Width = 210;
                    this.pcbGoalkeeper.Height = 100;
                    this.pcbGoalkeeper.Left = intGKStartX - 100;
                    this.pcbGoalkeeper.Top = intGKStartY - 20;
                }

                // If the keeper dives right
                else if (intGKDive == 3)
                {
                    // Move the keeper right and switch the picture box to diving right
                    this.pcbGoalkeeper.BackgroundImage = Resource1.gklowright;
                    this.pcbGoalkeeper.Width = 210;
                    this.pcbGoalkeeper.Height = 100;
                    this.pcbGoalkeeper.Left = intGKStartX + 80;
                    this.pcbGoalkeeper.Top = intGKStartY - 20;
                }

                // If the keeper stays in the middle
                else
                {
                    // Keep the keeper in the middle
                    this.pcbGoalkeeper.BackgroundImage = Resource1.gkprep;
                    this.pcbGoalkeeper.Width = 135;
                    this.pcbGoalkeeper.Height = 125;
                    this.pcbGoalkeeper.Left = intGKStartX;
                    this.pcbGoalkeeper.Top = intGKStartY;
                }
            }
        }


        public void tmrBall_Tick(object sender, EventArgs e)
        {
            // Setting the change in x and y between ball and target
            intDeltaX = Program.intTargetX - this.pcbGameball.Left;
            intDeltaY = Program.intTargetY - this.pcbGameball.Top;

            // Finding the angle (tan inverse) from the change in x and y between the ball and target
            dblAngle = Math.Atan2(intDeltaY, intDeltaX);

            // Vector Math (The amount the ball will travel across the hypotenuse (direction of flight) is broken up into x and y components to add them each tick until we reach our point)
            this.pcbGameball.Left += (int)(Program.intBallSpeed * Math.Cos(dblAngle));
            this.pcbGameball.Top += (int)(Program.intBallSpeed * Math.Sin(dblAngle));

            dblDistance = Math.Sqrt(Math.Pow(intDeltaX, 2) + Math.Pow(intDeltaY, 2));

            // Based on how far the ball is away from the target, it determines the size.
            dblScale = 0.5 + (dblDistance / 600.0) * 0.5;
            this.pcbGameball.Width = (int)(50 * dblScale);
            this.pcbGameball.Height = this.pcbGameball.Width;

            if (dblDistance < Program.intBallSpeed)
            {
                tmrBall.Enabled = false;
                CheckResult();
            }
        }

        public void CheckResult()
        {

            // If horizontal is wide (< 160 or > 605) OR Vertical is high (< 120)
            if (Program.intTargetX < 160 || Program.intTargetX > 605 || pcbTarget.Top < 120)
            {
                boolIsGoal = false; // Guaranteed Miss
            }
            // If it is inside the Goal Area
            else
            {
                // Check if the Goalkeeper saves it
                bool isSaved = CalculateSaveChance(intGKDive, Program.intTargetX);
                if (isSaved == true)
                {
                    // If so, no goal
                    boolIsGoal = false;
                }

                else
                {
                    // If not, goal
                    boolIsGoal = true;
                }
            }

            // Update attempts
            Program.intPlayerAttempts++;

            // Update the scoreboard and score
            if (boolIsGoal == true)
            {
                Program.intPlayerScore++;
                boolIsPlayer = true;
                UpdateVisualGoalSlot();
            }
            else
            {
                boolIsPlayer = true;
                UpdateVisualGoalSlot();
            }
            // Put target back in its place
            this.pcbTarget.Left = 180;
            this.pcbTarget.Top = 260;

            // Simulate the AI's turn
            SimulateAITurn();

            // Show the score after each and reset the round for the next round of kicks
            if (Program.intPlayerAttempts < 5)
            {
                MessageBox.Show("Score: " + Program.intPlayerScore + " - " + Program.intOpponentScore);
                ResetRound();
            }
            else
            {
                // Find the winner after all kicks are up
                DetermineWinner();
            }
        }

        // Method for updating scoreboard
        public void UpdateVisualGoalSlot()
        {
            if (boolIsPlayer==true)
            {
                if (boolIsGoal == true)
                {
                    if (Program.intPlayerAttempts == 1)
                    {
                        this.pcbPlayerGoal1.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intPlayerAttempts == 2)
                    {
                        this.pcbPlayerGoal2.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intPlayerAttempts == 3)
                    {
                        this.pcbPlayerGoal3.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intPlayerAttempts == 4)
                    {
                        this.pcbPlayerGoal4.BackgroundImage = Resource1.goal;
                    }

                    else
                    {
                        this.pcbPlayerGoal5.BackgroundImage = Resource1.goal;
                    }
                }

                else
                {
                    if (Program.intPlayerAttempts == 1)
                    {
                        this.pcbPlayerGoal1.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intPlayerAttempts == 2)
                    {
                        this.pcbPlayerGoal2.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intPlayerAttempts == 3)
                    {
                        this.pcbPlayerGoal3.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intPlayerAttempts == 4)
                    {
                        this.pcbPlayerGoal4.BackgroundImage = Resource1.miss;
                    }

                    else
                    {
                        this.pcbPlayerGoal5.BackgroundImage = Resource1.miss;
                    }
                }
            }

            else
            {
                if (boolIsGoal == true)
                {
                    if (Program.intOpponentAttempts == 1)
                    {
                        this.pcbOpponentGoal1.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intOpponentAttempts == 2)
                    {
                        this.pcbOpponentGoal2.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intOpponentAttempts == 3)
                    {
                        this.pcbOpponentGoal3.BackgroundImage = Resource1.goal;
                    }

                    else if (Program.intOpponentAttempts == 4)
                    {
                        this.pcbOpponentGoal4.BackgroundImage = Resource1.goal;
                    }

                    else
                    {
                        this.pcbOpponentGoal5.BackgroundImage = Resource1.goal;
                    }
                }

                else
                {
                    if (Program.intOpponentAttempts == 1)
                    {
                        this.pcbOpponentGoal1.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intOpponentAttempts == 2)
                    {
                        this.pcbOpponentGoal2.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intOpponentAttempts == 3)
                    {
                        this.pcbOpponentGoal3.BackgroundImage = Resource1.miss;
                    }

                    else if (Program.intOpponentAttempts == 4)
                    {
                        this.pcbOpponentGoal4.BackgroundImage = Resource1.miss;
                    }

                    else
                    {
                        this.pcbOpponentGoal5.BackgroundImage = Resource1.miss;
                    }
                }
            }
        }

        public void SimulateAITurn()
        {
            Program.intOpponentAttempts++;
            intRandom = rand.Next(1, 101);
            if (intRandom > 30)
            {
                Program.intOpponentScore++;
                boolIsPlayer = false;
                boolIsGoal = true;
                UpdateVisualGoalSlot();
            }
            else
            {
                boolIsPlayer = false;
                boolIsGoal = false;
                UpdateVisualGoalSlot();
            }
        }
        // Input: 2 integers. Direction of GK dive and X value of the ball
        // Output: Boolean (save or no save)
        // Purpose: Determine if the GK saved the shot or not
        private bool CalculateSaveChance(int dive, int x)
        {
            intRandom = rand.Next(1, 101);

            if (x >= 296 && x <= 475)
            {
                return intRandom <= 90; // Middle (90% chance)
            }
            else if (x >= 180 && x <= 295) // Left Side
            {
                if (dive == 1) // If dived the correct side
                {
                    if (x <= 215)
                    {
                        return intRandom <= 30; // If well placed (30% chance)
                    }
                    else return intRandom <= 90; // If normal (90% chance)
                }
            }
            else if (x >= 476 && x <= 588) // Right Side
            {
                if (dive == 3) // If dived correct side
                {
                    if (x >= 543) return intRandom <= 30; // Well placed (30%)
                    else return intRandom <= 90; // Standard (90%)
                }
            }
            return false; // Keeper dived wrong way
        }

        // Determine who won
        public void DetermineWinner()
        {
            if (Program.intPlayerScore > Program.intOpponentScore) // If player scored more
            {
                Program.intWinStreak++;
                MessageBox.Show("Match Won! Streak: " + Program.intWinStreak);
                ResetForNextMatch(); // Prepare next game
            }
            else if (Program.intOpponentScore > Program.intPlayerScore) // If opponent scored more
            {
                MessageBox.Show("Match Lost! Final Streak: " + Program.intWinStreak);
                Program.strPlayerCountry = ""; // Reset country (all other stats reset already when the player loads back in)
                UpdateArray();
                MainMenu frm = new MainMenu(); // End game and return to main menu
                frm.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Draw! Replaying final round."); // Replaying if draw
                Program.intPlayerAttempts = 4;
                Program.intOpponentAttempts = 4;
                ResetRound();
            }
        }

        public void ResetForNextMatch()
        {
            // Resetting all stats
            Program.intPlayerScore = 0;
            Program.intOpponentScore = 0;
            Program.intPlayerAttempts = 0;
            Program.intOpponentAttempts = 0;
            intTargetSpeed = 8;

            // Resettimg scoreboard
            this.pcbPlayerGoal1.BackgroundImage = Resource1.notshot;
            this.pcbPlayerGoal2.BackgroundImage = Resource1.notshot;
            this.pcbPlayerGoal3.BackgroundImage = Resource1.notshot;
            this.pcbPlayerGoal4.BackgroundImage = Resource1.notshot;
            this.pcbPlayerGoal5.BackgroundImage = Resource1.notshot;

            this.pcbOpponentGoal1.BackgroundImage = Resource1.notshot;
            this.pcbOpponentGoal2.BackgroundImage = Resource1.notshot;
            this.pcbOpponentGoal3.BackgroundImage = Resource1.notshot;
            this.pcbOpponentGoal4.BackgroundImage = Resource1.notshot;
            this.pcbOpponentGoal5.BackgroundImage = Resource1.notshot;

            // Preparing game
            PrepareGame();
        }

        // Updating the arrays after the game ended
        public void UpdateArray()
        {

            if (Program.intBoardScores.Length > 0)
            {
                // Preparing temp arrays to be longer
                strTemp = new string[Program.strBoardNames.Length + 1];
                intTemp = new int[Program.intBoardScores.Length + 1];

                // Transferring from old to temp
                for (int i = 0; i < Program.strBoardNames.Length; i++)
                {
                    strTemp[i] = Program.strBoardNames[i];
                    intTemp[i] = Program.intBoardScores[i];
                }

                // Adding new data
                strTemp[Program.strBoardNames.Length] = Program.strPlayerName;
                intTemp[Program.strBoardNames.Length] = Program.intWinStreak;

                // Preparing main arrays to be longer
                Program.strBoardNames = new string[strTemp.Length];
                Program.intBoardScores = new int[intTemp.Length];

                // Transferring back to main arrays
                for (int i = 0; i < strTemp.Length; i++)
                {
                    Program.strBoardNames[i] = strTemp[i];
                    Program.intBoardScores[i] = intTemp[i];
                }
            }

            // If first entry
            else
            {
                // Set up for 1 entry and input
                Program.strBoardNames = new string[1];
                Program.intBoardScores = new int[1];

                Program.strBoardNames[0] = Program.strPlayerName;
                Program.intBoardScores[0] = Program.intWinStreak;
            }

            // Reset
            Program.strPlayerName = "";
            Program.intWinStreak = 0;
        }

        public void pcbMystery_Click(object sender, EventArgs e)
        {
            // Set the box clicked to true
            boolClickedBox = true;

            // Random number for debuff/buffs
            intRandom = rand.Next(1, 101);

            if (intRandom > 90) // 10% chance of major debuff
            {
                intTargetSpeed += 10;
                MessageBox.Show("Major Debuff: + 10 target speed");
            }

            else if (intRandom > 50) // 40% chance of Normal debuff
            {
                intTargetSpeed += 5;
                MessageBox.Show("Debuff: + 5 target speed");
            }
            else // 50% chance of buff 
            {
                intTargetSpeed = intTargetSpeed / 2;
                MessageBox.Show("Buff: Half target speed");
            }
        }

        // Input: 1 integer
        // Output: Integer for y
        // Purpose: Copy the y=x^2 graph. Plugging in values for x
        public int BoxParabola(int intBoxX)
        {
            return (int)((Math.Pow(intBoxX, 2))/10);
        }

        // Shoot button
        public void btnShoot_Click(object sender, EventArgs e)
        {
            // Update phase based on button click
            if (intPhase == 1)
            {
                intPhase = 2;
            }

            // When fully locked in
            else if (intPhase == 2)
            {
                intPhase = 3;
                tmrGame.Enabled = false; // Closing the game timer
                boolClickedBox = false; // Resetting the box clicked variable

                // Resetting the mystery box back to normal
                this.pcbMystery.Visible = false;
                intBoxChangeX = 0;
                intBoxChangeY = 0;
                this.pcbMystery.Top = 10;

                // Centering the target after it has been locked in
                Program.intTargetX = this.pcbTarget.Left + this.pcbTarget.Width / 2;
                Program.intTargetY = this.pcbTarget.Top + this.pcbTarget.Height / 2;
                Program.intBallStartX = this.pcbGameball.Left;
                Program.intBallStartY = this.pcbGameball.Top;
                Program.intBallOriginalSize = this.pcbGameball.Width;

                intRandom = rand.Next(1, 11); 
                
                // 1=L, 2=M, 3=R

                // 40% chance going left
                if (intRandom <= 4)
                {
                    intGKDive = 1;
                } 

                // 20% chance going middle
                else if (intRandom <= 6)
                {
                    intGKDive = 2;
                }

                // 40% chance going right
                else
                {
                    intGKDive = 3;
                }
                AnimateGoalkeeper();
                tmrBall.Enabled = true;
            }
        }
    }
}