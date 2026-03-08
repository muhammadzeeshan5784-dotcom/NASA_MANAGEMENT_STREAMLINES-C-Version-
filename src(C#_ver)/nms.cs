//NASA MANAGEMENT STREAMLINES by Muhammad Zeeshan
// (still under construction)
// due to inflation the work is stopped for a while because we have enough money for fuel
// for the rockets but do not worry
using System;
using System.IO;
using System.Threading;

namespace NasaManagementSystem
{
    class Program
    {
        // Colouring Elements
        public const string RD = "\x1b[31m";
        public const string GRN = "\x1b[32m";
        public const string YLW = "\x1b[33m";
        public const string BL = "\x1b[34m";
        public const string MGD = "\x1b[35m";
        public const string CYN = "\x1b[36m";
        public const string WHT = "\x1b[37m";
        public const string GRA = "\x1b[90m";
        public const string RST = "\x1b[0m";

        public const int MAX_USERS = 200;
        public const int MAX_HIRES = 200;
        public const int MAX_MISSIONS = 200;
        public const int MAX_INVENTORY = 500;
        public const int MAX_ASTRO = 100;
        public const int MAX_LOGS = 1000;
        public const int MAX_PLANETS = 100;

        // Visuals
        static void gotoxy(int x, int y)
        {
            Console.SetCursorPosition(x, y);
        }

        static void setCursor(bool visible)
        {
            Console.CursorVisible = visible;
        }

        static void drawLogo(bool animate = false)
        {
            Console.Clear();
            int X = 20;
            int Y = 3;
            string[] logo = new string[] {
                RD + "  _   _      _    ____      _    " + RST,
                RD + " | \\ | |    / \\  / ___|    / \\   " + RST,
                RD + " |  \\| |   / _ \\ \\___ \\   / _ \\  " + RST,
                RD + " | |\\  |  / ___ \\ ___) | / ___ \\ " + RST,
                RD + " |_| \\_| /_/   \\_\\____/ /_/   \\_\\" + RST,
                YLW + "              MANAGEMENT SYSTEM" + RST
            };
            string[] ufo = new string[] {
                CYN + "       _.---._    " + RST,
                CYN + "     .'       '.  " + RST,
                CYN + " _.-~___________~-._" + RST,
                CYN + "(___________________)" + RST,
                CYN + "     I  I  I  I   " + RST
            };

            for (int i = 0; i < 6; i++)
            {
                gotoxy(X, Y + i);
                if (animate)
                {
                    animations(logo[i], 5);
                }
                else
                {
                    Console.Write(logo[i]);
                }
                if (i < 5)
                {
                    Console.Write(ufo[i]);
                }
                Console.WriteLine();
            }

            gotoxy(X + 15, Y + 7);
            if (animate)
            {
                animations(CYN + "Taking you beyond the horizon... " + RST, 20);
            }
            else
            {
                Console.Write(CYN + "Taking you beyond the horizon..." + RST);
            }
        }

        static void drawBox(int x, int y, int w, int h)
        {
            gotoxy(x, y);
            Console.Write("+");
            for (int i = 0; i < w - 2; i++)
                Console.Write("-");
            Console.Write("+");
            for (int i = 1; i < h - 1; i++)
            {
                gotoxy(x, y + i);
                Console.Write("|");
                gotoxy(x + w - 1, y + i);
                Console.Write("|");
            }
            gotoxy(x, y + h - 1);
            Console.Write("+");
            for (int i = 0; i < w - 2; i++)
                Console.Write("-");
            Console.Write("+");
        }

        static void animations(string t, int s)
        {
            foreach (char c in t)
            {
                Console.Write(c);
                Thread.Sleep(s);
            }
        }

        static void clearKeyboardBuffer()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

        static void pause()
        {
            Console.Write("\n[Press Key]");
            Console.ReadKey(true);
        }

        // Input
        static string getLine(string p)
        {
            if (p != "")
                Console.Write(p);
            return Console.ReadLine();
        }

        static int getInt(string p, int min, int max)
        {
            int v;
            while (true)
            {
                if (p != "")
                    Console.Write(p);
                string input = Console.ReadLine();
                if (int.TryParse(input, out v) && v >= min && v <= max)
                {
                    return v;
                }
                Console.Write(RD + "   Invalid Input. Range (" + min + "-" + max + "): " + RST);
            }
        }

        static double getDouble(string p, double min, double max)
        {
            double v;
            while (true)
            {
                if (p != "")
                    Console.Write(p);
                string input = Console.ReadLine();
                if (double.TryParse(input, out v) && v >= min && v <= max)
                {
                    return v;
                }
                Console.Write(RD + "   Invalid Input. Range (" + min + "-" + max + "): " + RST);
            }
        }

        static bool isValidUsername(string u)
        {
            if (u.Length < 4 || u.Length > 10)
                return false;
            foreach (char c in u)
                if (!char.IsLetterOrDigit(c))
                    return false;
            return true;
        }

        static bool isValidPassword(string p)
        {
            if (p.Length < 6)
                return false;
            bool small = false;
            bool large = false;
            bool digits = false;
            bool specialChar = false;

            for (int i = 0; i < p.Length; i++)
            {
                if (p[i] >= 'a' && p[i] <= 'z')
                    small = true;
                else if (p[i] >= 'A' && p[i] <= 'Z')
                    large = true;
                else if (p[i] >= '0' && p[i] <= '9')
                    digits = true;
                else
                    specialChar = true;
            }
            return (small && large && digits && specialChar);
        }

        static void exitSystem()
        {
            Console.Clear();
            gotoxy(5, 5);
            Console.WriteLine(RD + "SHUTTING DOWN SYSTEM..." + RST);
            Thread.Sleep(1000);
            Environment.Exit(0);
        }

        static void about()
        {
            drawLogo();
            drawBox(10, 12, 80, 18);

            gotoxy(42, 13);
            animations(YLW + "ABOUT THIS APP" + RST, 20);

            gotoxy(18, 16);
            Console.Write(MGD + "Welcome to the NASA(National Aeronautics and Space Administration)");
            gotoxy(18, 17);
            Console.Write(MGD + "Management Streamlines");

            gotoxy(18, 19);
            Console.Write(BL + "This app will take you through the histories of this planet and ");
            gotoxy(38, 20);
            Console.Write(BL + "mysteries of the universe ");

            gotoxy(38, 25);
            Console.Write(RD + "Version 1.7.1958 by Zeeshan\n");

            gotoxy(40, 24);
            Console.Write(GRN + "App under construction." + RST);
            gotoxy(18, 22);
            Console.Write(RD + "Be careful! you can hit by an asteroid. Play safe, stay safe" + RST);

            gotoxy(18, 27);
            Console.Write(GRN + "Press any key..." + RST);
            Console.ReadKey(true);
        }

        static void history()
        {
            drawLogo();
            drawBox(5, 12, 90, 22);

            gotoxy(35, 13);
            animations(MGD + "NASA HISTORY" + RST, 20);

            gotoxy(10, 15);
            Console.Write("National Aeronautics and Space Administration is US Agency established in 1958");
            gotoxy(10, 16);
            Console.Write("It is responsible for doing research for science and Technology in space and air.");

            gotoxy(15, 18);
            Console.Write(CYN + "1. Apollo 11(1969)" + RST);
            gotoxy(12, 19);
            Console.Write("First human landed on the Moon.");

            gotoxy(15, 21);
            Console.Write(CYN + "2. STS-1(1981)" + RST);
            gotoxy(12, 22);
            Console.Write("First orbital flight of Space Shuttle.");

            gotoxy(15, 24);
            Console.Write(CYN + "3. Mars Pathfinder (1997)" + RST);
            gotoxy(12, 25);
            Console.Write("Landed a base station on Mars.");

            gotoxy(17, 27);
            Console.Write(MGD + "Now it's time to carve our own history, to go beyond the horizon" + RST);

            gotoxy(10, 29);
            Console.Write(GRN + "Press any key..." + RST);
            Console.ReadKey(true);
        }

        // ==========================================
        // MAIN FUNCTION (ROOT)
        // ==========================================
        static void Main(string[] args)
        {
            // Variables Declaration and Initialization
            //  User Data
            string[] user_Name = new string[MAX_USERS];
            string[] user_Pass = new string[MAX_USERS];
            string[] user_Role = new string[MAX_USERS];
            string[] user_Dept = new string[MAX_USERS];
            int userCount = 0;
            int currentUserIdx = -1;
            int loginAttempts = 0;

            // Hiring Data
            string[] hire_User = new string[MAX_HIRES];
            string[] hire_Role = new string[MAX_HIRES];
            string[] hire_Exp = new string[MAX_HIRES];
            string[] hire_Status = new string[MAX_HIRES];
            string[] hire_Name = new string[MAX_HIRES];
            string[] hire_Edu = new string[MAX_HIRES];
            int hireCount = 0;

            // Mission Data
            string[] mis_Name = new string[MAX_MISSIONS];
            string[] mis_Code = new string[MAX_MISSIONS];
            string[] mis_Date = new string[MAX_MISSIONS];
            string[] mis_Vehicle = new string[MAX_MISSIONS];
            string[] mis_Status = new string[MAX_MISSIONS];
            string[] mis_Requester = new string[MAX_MISSIONS];
            double[] mis_Budget = new double[MAX_MISSIONS];
            double[] mis_Cost = new double[MAX_MISSIONS];
            int missionCount = 0;

            // Agency Finance
            double agencyBudget = 50.0; // Billions

            // Inventory Data
            string[] inv_Name = new string[MAX_INVENTORY];
            string[] inv_Cat = new string[MAX_INVENTORY];
            string[] inv_Unit = new string[MAX_INVENTORY];
            double[] inv_Qty = new double[MAX_INVENTORY];
            double[] inv_Cost = new double[MAX_INVENTORY];
            int inventoryCount = 0;

            // Astronaut Data
            string[] ast_Name = new string[MAX_ASTRO];
            string[] ast_Rank = new string[MAX_ASTRO];
            string[] ast_Status = new string[MAX_ASTRO];
            int astroCount = 0;

            // Planet Data
            string[] pl_Name = new string[MAX_PLANETS];
            string[] pl_Type = new string[MAX_PLANETS];
            string[] pl_Atmosphere = new string[MAX_PLANETS];
            double[] pl_Dist = new double[MAX_PLANETS];
            double[] pl_Grav = new double[MAX_PLANETS];
            int planetCount = 0;

            // Exoplanet Data
            string[] exo_Name = new string[MAX_PLANETS];
            string[] exo_Type = new string[MAX_PLANETS];
            double[] exo_Dist = new double[MAX_PLANETS];
            bool[] exo_Habitable = new bool[MAX_PLANETS];
            int exoCount = 0;

            // Log Data
            string[] log_Action = new string[MAX_LOGS];
            int logCount = 0;

            // initialization
            init_Database(user_Name, user_Pass, user_Role, user_Dept, ref userCount,
                          hire_User, hire_Role, hire_Exp, hire_Status, hire_Name, hire_Edu, ref hireCount,
                          mis_Name, mis_Code, mis_Date, mis_Vehicle, mis_Status, mis_Budget, mis_Requester, mis_Cost, ref missionCount, ref agencyBudget,
                          inv_Name, inv_Cat, inv_Qty, inv_Unit, inv_Cost, ref inventoryCount,
                          ast_Name, ast_Rank, ast_Status, ref astroCount,
                          pl_Name, pl_Type, pl_Dist, pl_Grav, pl_Atmosphere, ref planetCount,
                          exo_Name, exo_Dist, exo_Type, exo_Habitable, ref exoCount,
                          log_Action, ref logCount);

            // Root Instructions
            Console.Title = "NASA HORIZON - PROJECT TITAN";
            setCursor(false);
            Console.Clear();
            Console.Write(RD + "Please Wait! Initializing the Boot");
            Thread.Sleep(500);
            Console.Write(".");
            Thread.Sleep(700);
            Console.Write(".");
            Thread.Sleep(900);
            Console.Write(".");
            drawLogo(true);
            Thread.Sleep(500);

            // Main Menu
            while (true)
            {
                drawLogo(false);
                clearKeyboardBuffer();
                int boxX = 25;
                int boxY = 12;

                gotoxy(boxX, boxY + 1);
                Console.WriteLine(WHT + "1. Sign In" + RST);

                gotoxy(boxX, boxY + 2);
                Console.WriteLine(WHT + "2. Sign Up" + RST);

                gotoxy(boxX, boxY + 3);
                Console.WriteLine(WHT + "3. History" + RST);

                gotoxy(boxX, boxY + 4);
                Console.WriteLine(WHT + "4. About" + RST);

                gotoxy(boxX, boxY + 5);
                Console.WriteLine(WHT + "5. Exit" + RST);

                gotoxy(boxX - 3, boxY + 7);
                Console.Write(YLW + "Select Option: " + RST);

                char choice = Console.ReadKey(true).KeyChar;
                if (choice == '1')
                {
                    // Takes input and validates it
                    int attempts = 0;
                    bool loginSuccess = false;

                    while (attempts < 3 && !loginSuccess)
                    {
                        drawLogo();
                        drawBox(8, 12, 80, 20);
                        gotoxy(35, 13);
                        Console.Write(BL + "Sign IN" + RST);
                        gotoxy(20, 14);
                        Console.Write(YLW + "Welcome back, Let's continue where you left" + RST);

                        gotoxy(20, 16);
                        string u = getLine("Username: ");
                        gotoxy(20, 18);
                        string p = getLine("Password: ");

                        currentUserIdx = validateLogin(u, p, user_Name, user_Pass, userCount, log_Action, ref logCount);

                        gotoxy(18, 21);
                        if (currentUserIdx != -1)
                        {
                            loginSuccess = true;
                            addLog("Login Success: " + u, log_Action, ref logCount);
                            animations(GRN + "Login Successful! Welcome " + u + RST, 15);
                            gotoxy(18, 22);
                            animations(GRN + "Let's Embark on the journey to explore universe" + RST, 10);
                            Thread.Sleep(1500);

                            // Hand over Everything to Dashboard
                            dashboard_Main(user_Name, user_Pass, user_Role, user_Dept, ref userCount, ref currentUserIdx,
                                           hire_User, hire_Role, hire_Exp, hire_Status, hire_Name, hire_Edu, ref hireCount,
                                           mis_Name, mis_Code, mis_Date, mis_Vehicle, mis_Status, mis_Budget, mis_Requester, mis_Cost, ref missionCount, ref agencyBudget,
                                           inv_Name, inv_Cat, inv_Qty, inv_Unit, inv_Cost, ref inventoryCount,
                                           ast_Name, ast_Rank, ast_Status, ref astroCount,
                                           pl_Name, pl_Type, pl_Dist, pl_Grav, pl_Atmosphere, ref planetCount,
                                           exo_Name, exo_Dist, exo_Type, exo_Habitable, ref exoCount,
                                           log_Action, ref logCount);
                        }
                        else
                        {
                            attempts++;
                            animations(RD + "Oops! Login failed. Seems Aliens destroyed your login data" + RST, 5);

                            if (attempts < 3)
                            {
                                gotoxy(18, 23);
                                Console.Write(YLW + "Attempts remaining: " + (3 - attempts) + RST);
                                gotoxy(18, 24);
                                Console.Write(CYN + "Press any key to try again..." + RST);
                                Console.ReadKey(true);
                            }
                            else
                            {
                                gotoxy(18, 23);
                                Console.Write(RD + "Maximum attempts exceeded!" + RST);
                                Thread.Sleep(1000);
                                Console.Clear();
                                drawLogo(false);
                                drawBox(15, 14, 70, 8);
                                gotoxy(28, 16);
                                Console.Write(RD + "LOGIN FAILED - MULTIPLE INVALID ATTEMPTS" + RST);
                                gotoxy(30, 18);
                                Console.Write(YLW + "Returning to main menu for security..." + RST);
                                Thread.Sleep(2000);
                            }
                        }
                    }
                }
                else if (choice == '2')
                {
                    drawLogo(false);
                    drawBox(8, 12, 80, 20);
                    gotoxy(25, 14);
                    Console.Write(GRN + "Welcome to NASA Management System" + RST);
                    gotoxy(40, 13);
                    Console.Write(BL + "Sign UP" + RST);

                    string u = "", p = "";

                    // Takes username and validates it
                    while (true)
                    {
                        gotoxy(17, 16);
                        Console.Write(RD + "Instructions--> " + YLW + "Username must be 4-10 characters" + RST);
                        gotoxy(17, 17);
                        Console.Write(YLW + "NO Space allowed, Just Numerals and Alphabets" + RST);

                        gotoxy(25, 18);
                        Console.Write("Username:                     ");
                        gotoxy(25, 18);
                        u = getLine("Username: ");

                        if (isValidUsername(u))
                        {
                            break;
                        }
                        gotoxy(17, 20);
                        Console.Write(RD + "Invalid Username! Follow the Instructions" + RST);
                        Thread.Sleep(900);
                        gotoxy(17, 20);
                        Console.Write("                                          ");
                    }

                    // Takes passsword and validates it
                    while (true)
                    {
                        gotoxy(17, 22);
                        Console.Write(RD + "Instructions-->" + YLW + "Password must be min 6 characters" + RST);
                        gotoxy(17, 23);
                        Console.Write(YLW + "Min 1 num, 1 small and 1 capital letter and 1 Special Char" + RST);

                        gotoxy(25, 24);
                        Console.Write("Password:                    ");
                        gotoxy(25, 24);
                        p = getLine("Password: ");

                        // If the credentials meets the requirement then sign up successful
                        if (isValidPassword(p))
                        {
                            break;
                        }
                        gotoxy(17, 25);
                        Console.Write(RD + " Invalid Password! Follow the instructions" + RST);
                        Thread.Sleep(900);
                        gotoxy(17, 25);
                        Console.Write("                                                       ");
                    }

                    if (registerUser(u, p, user_Name, user_Pass, user_Role, user_Dept, ref userCount, log_Action, ref logCount))
                    {
                        gotoxy(18, 27);
                        animations(GRN + "Account Created Successfully!" + RST, 20);
                        gotoxy(18, 28);
                        animations(GRN + "Now you are part of this cosmic Family" + RST, 20);
                        Thread.Sleep(1500);
                    }
                    else
                    {
                        gotoxy(18, 27);
                        Console.Write(RD + "Registration failed (Duplicate or Database is Full)!" + RST);
                        Thread.Sleep(1500);
                    }
                }
                else if (choice == '3')
                    history();
                else if (choice == '4')
                    about();
                else if (choice == '5')
                    exitSystem();
                else
                {
                    if (loginAttempts >= 3)
                    {
                        Environment.Exit(0);
                    } // Safety catch
                }
            }
        }

        // ==========================================
        // Initialization
        // ==========================================
        static void init_Database(string[] U, string[] P, string[] R, string[] D, ref int uC,
                   string[] hU, string[] hR, string[] hE, string[] hS, string[] hN, string[] hEd, ref int hC,
                   string[] mName, string[] mCode, string[] mDate, string[] mVehicle, string[] mStatus, double[] mBudget, string[] mReq, double[] mCost, ref int mCount, ref double AgencyBudget,
                   string[] iName, string[] iCat, double[] iQty, string[] iUnit, double[] iCost, ref int iCount,
                   string[] aName, string[] aRank, string[] aStatus, ref int aCount,
                   string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount,
                   string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount,
                   string[] lAction, ref int lCount)
        {
            init_Users(U, P, R, D, ref uC);
            loadHires(hU, hR, hE, hS, hN, hEd, ref hC);
            init_Missions(mName, mCode, mVehicle, mStatus, mBudget, mReq, mCost, ref mCount, mDate);
            loadMissions(ref mCount, mName, mCode, mVehicle, mStatus, mBudget, mReq, mCost, ref AgencyBudget, mDate);
            init_Inventory(iName, iCat, iQty, iUnit, iCost, ref iCount);
            loadInventory(ref iCount, iName, iCat, iQty, iUnit, iCost);
            init_Astronauts(aName, aRank, aStatus, ref aCount);
            loadAstronauts(ref aCount, aName, aRank, aStatus);
            init_Planets(pName, pType, pDist, pGrav, pAtm, ref pCount);
            loadPlanets(ref pCount, pName, pType, pDist, pGrav, pAtm);
            init_Exoplanets(eName, eDist, eType, eHabitable, ref eCount);
            loadExoplanets(ref eCount, eName, eDist, eType, eHabitable);
            loadLogs(ref lCount, lAction);
        }

        static void init_Users(string[] U, string[] P, string[] R, string[] D, ref int Cnt)
        {
            loadUsers(U, P, R, D, ref Cnt);
            if (Cnt == 0)
            {
                U[0] = "themystery"; P[0] = "29July1958"; R[0] = "admin"; D[0] = "HQ";
                U[1] = "flight"; P[1] = "flight123"; R[1] = "staff"; D[1] = "FLT";
                U[2] = "eng"; P[2] = "engineer1"; R[2] = "staff"; D[2] = "ENG";
                Cnt = 3;
                saveUsers(U, P, R, D, Cnt);
            }
        }

        static void init_Missions(string[] N, string[] C, string[] V, string[] S, double[] B, string[] Req, double[] Cost, ref int Cnt, string[] Date)
        {
            if (Cnt > 0) return;
            N[0] = "Freedom 7"; C[0] = "MR-3"; V[0] = "Redstone"; S[0] = "Success"; B[0] = 0.1; Req[0] = "History"; Cost[0] = 0.1; Date[0] = "1961-05-05";
            N[1] = "Liberty Bell 7"; C[1] = "MR-4"; V[1] = "Redstone"; S[1] = "Success"; B[1] = 0.1; Req[1] = "History"; Cost[1] = 0.1; Date[1] = "1961-07-21";
            N[2] = "Friendship 7"; C[2] = "MA-6"; V[2] = "Atlas"; S[2] = "Success"; B[2] = 0.2; Req[2] = "History"; Cost[2] = 0.2; Date[2] = "1962-02-20";
            Cnt = 3;
        }

        static void init_Inventory(string[] N, string[] C, double[] Q, string[] U, double[] K, ref int Cnt)
        {
            if (Cnt > 0) return;
            N[0] = "Hydrazine Fuel"; C[0] = "Propulsion"; Q[0] = 5000; U[0] = "Units"; K[0] = 0.5;
            N[1] = "LOX Tank"; C[1] = "Propulsion"; Q[1] = 200; U[1] = "Units"; K[1] = 1.2;
            N[2] = "Heat Shield Tile"; C[2] = "Structure"; Q[2] = 1500; U[2] = "Units"; K[2] = 0.05;
            N[3] = "Solar Array"; C[3] = "Power"; Q[3] = 50; U[3] = "Units"; K[3] = 2.5;
            N[4] = "RTG Fuel Cell"; C[4] = "Power"; Q[4] = 10; U[4] = "Units"; K[4] = 15.0;
            N[5] = "Comm Antenna"; C[5] = "Electronics"; Q[5] = 25; U[5] = "Units"; K[5] = 3.0;
            N[6] = "Nav Computer"; C[6] = "Electronics"; Q[6] = 15; U[6] = "Units"; K[6] = 5.5;
            N[7] = "Life Support Module"; C[7] = "Habitation"; Q[7] = 8; U[7] = "Units"; K[7] = 8.0;
            N[8] = "Space Suit (EVA)"; C[8] = "Equipment"; Q[8] = 12; U[8] = "Units"; K[8] = 10.0;
            N[9] = "Rover Wheels"; C[9] = "Robotics"; Q[9] = 40; U[9] = "Units"; K[9] = 0.2;
            N[10] = "Camera Lens"; C[10] = "Optics"; Q[10] = 30; U[10] = "Units"; K[10] = 1.5;
            N[11] = "Thermal Blanket"; C[11] = "Structure"; Q[11] = 500; U[11] = "Units"; K[11] = 0.01;
            N[12] = "Docking Port"; C[12] = "Structure"; Q[12] = 5; U[12] = "Units"; K[12] = 4.5;
            N[13] = "Drill Bit (Diamond)"; C[13] = "Robotics"; Q[13] = 100; U[13] = "Units"; K[13] = 0.3;
            N[14] = "Sample Container"; C[14] = "Science"; Q[14] = 200; U[14] = "Units"; K[14] = 0.05;
            Cnt = 15;
        }

        static void init_Astronauts(string[] N, string[] R, string[] S, ref int Cnt)
        {
            if (Cnt > 0) return;
            N[0] = "Neil Armstrong"; R[0] = "Commander"; S[0] = "Retired";
            N[1] = "Buzz Aldrin"; R[1] = "Pilot"; S[1] = "Retired";
            N[2] = "Michael Collins"; R[2] = "Pilot"; S[2] = "Retired";
            N[3] = "Yuri Gagarin"; R[3] = "Cosmonaut"; S[3] = "Retired";
            N[4] = "Alan Shepard"; R[4] = "Commander"; S[4] = "Retired";
            N[5] = "John Glenn"; R[5] = "Pilot"; S[5] = "Retired";
            N[6] = "Victor Glover"; R[6] = "Commander"; S[6] = "Active";
            N[7] = "Reid Wiseman"; R[7] = "Commander"; S[7] = "Active";
            N[8] = "Christina Koch"; R[8] = "Specialist"; S[8] = "Active";
            Cnt = 9;
        }

        static void init_Planets(string[] N, string[] T, double[] D, double[] G, string[] A, ref int Cnt)
        {
            if (Cnt > 0) return;
            N[0] = "Mercury"; T[0] = "Rocky"; D[0] = 0.39; G[0] = 3.7; A[0] = "None";
            N[1] = "Venus"; T[1] = "Rocky"; D[1] = 0.72; G[1] = 8.87; A[1] = "Thick CO2";
            N[2] = "Earth"; T[2] = "Rocky"; D[2] = 1.0; G[2] = 9.81; A[2] = "N2/O2";
            N[3] = "Mars"; T[3] = "Rocky"; D[3] = 1.52; G[3] = 3.71; A[3] = "Thin CO2";
            N[4] = "Jupiter"; T[4] = "Gas"; D[4] = 5.2; G[4] = 24.79; A[4] = "H/He";
            N[5] = "Saturn"; T[5] = "Gas"; D[5] = 9.5; G[5] = 10.44; A[5] = "H/He";
            N[6] = "Uranus"; T[6] = "Ice"; D[6] = 19.2; G[6] = 8.69; A[6] = "H/He/CH4";
            N[7] = "Neptune"; T[7] = "Ice"; D[7] = 30.0; G[7] = 11.15; A[7] = "H/He/CH4";
            Cnt = 8;
        }

        static void init_Exoplanets(string[] N, double[] D, string[] T, bool[] H, ref int Cnt)
        {
            if (Cnt > 0) return;
            N[0] = "Proxima Centauri b"; D[0] = 4.2; H[0] = true; T[0] = "Super Earth";
            N[1] = "TRAPPIST-1e"; D[1] = 39.0; H[1] = true; T[1] = "Earth-size";
            N[2] = "Kepler-186f"; D[2] = 500.0; H[2] = true; T[2] = "Earth-size";
            N[3] = "Kepler-22b"; D[3] = 600.0; H[3] = true; T[3] = "Super Earth";
            N[4] = "HD 209458 b"; D[4] = 150.0; H[4] = false; T[4] = "Hot Jupiter";
            Cnt = 5;
        }

        //Storage Modules
        static void saveUsers(string[] U, string[] P, string[] R, string[] D, int C)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_users.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++)
                    {
                        w.WriteLine($"{U[i]}|{P[i]}|{R[i]}|{D[i]}");
                    }
                }
            }
            catch { }
        }

        static void loadUsers(string[] U, string[] P, string[] R, string[] D, ref int C)
        {
            if (!File.Exists("horizon_users.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_users.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_USERS; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 4)
                            {
                                U[i] = parts[0]; P[i] = parts[1]; R[i] = parts[2]; D[i] = parts[3];
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void saveLogs(int C, string[] lA)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_logs.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++) w.WriteLine(lA[i]);
                }
            }
            catch { }
        }

        static void loadLogs(ref int C, string[] lA)
        {
            if (!File.Exists("horizon_logs.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_logs.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_LOGS; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            lA[i] = line;
                            C++;
                        }
                    }
                }
            }
            catch { }
        }

        static void saveHires(string[] HU, string[] HR, string[] HE, string[] HS, string[] HN, string[] HEd, int C)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_hires.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++)
                        w.WriteLine($"{HU[i]}|{HR[i]}|{HE[i]}|{HS[i]}|{HN[i]}|{HEd[i]}");
                }
            }
            catch { }
        }

        static void loadHires(string[] HU, string[] HR, string[] HE, string[] HS, string[] HN, string[] HEd, ref int C)
        {
            if (!File.Exists("horizon_hires.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_hires.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_HIRES; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 6)
                            {
                                HU[i] = parts[0]; HR[i] = parts[1]; HE[i] = parts[2];
                                HS[i] = parts[3]; HN[i] = parts[4]; HEd[i] = parts[5];
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void saveMissions(int C, string[] N, string[] S, string[] Req, double[] Cost, double Budget, string[] Date)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_missions.txt"))
                {
                    w.WriteLine($"{C} {Budget}");
                    for (int i = 0; i < C; i++)
                        w.WriteLine($"{N[i]}|{S[i]}|{Req[i]}|{Cost[i]}|{Date[i]}");
                }
            }
            catch { }
        }

        static void loadMissions(ref int C, string[] N, string[] Code, string[] V, string[] S, double[] B, string[] Req, double[] Cost, ref double Budget, string[] Date)
        {
            if (!File.Exists("horizon_missions.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_missions.txt"))
                {
                    string header = r.ReadLine();
                    if (header == null) return;
                    string[] hp = header.Split(' ');
                    if (hp.Length >= 2 && int.TryParse(hp[0], out int cnt) && double.TryParse(hp[1], out double bud))
                    {
                        Budget = bud;
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_MISSIONS; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 5)
                            {
                                N[i] = parts[0];
                                S[i] = parts[1];
                                Req[i] = parts[2];
                                if (double.TryParse(parts[3], out double cst)) Cost[i] = cst;
                                Date[i] = parts[4];
                                Code[i] = "MSN-" + (i + 101);
                                V[i] = "TBD";
                                B[i] = Cost[i];
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void dashboard_Main(string[] U, string[] P, string[] R, string[] D, ref int uC, ref int idx,
                    string[] hU, string[] hR, string[] hE, string[] hS, string[] hN, string[] hEd, ref int hC,
                    string[] mName, string[] mCode, string[] mDate, string[] mVehicle, string[] mStatus, double[] mBudget, string[] mReq, double[] mCost, ref int mCount, ref double Budget,
                    string[] iName, string[] iCat, double[] iQty, string[] iUnit, double[] iCost, ref int iCount,
                    string[] aName, string[] aRank, string[] aStatus, ref int aCount,
                    string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount,
                    string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount,
                    string[] lAction, ref int lCount)
        {
            bool stay = true;
            while (stay)
            {
                drawLogo(false);
                drawBox(10, 10, 80, 18);
                gotoxy(38, 11);
                Console.Write(BL + "DASHBOARD" + RST);
                int x = 25, y = 13;

                // Displays user's information
                gotoxy(60, 11);
                Console.Write("User: " + U[idx]);
                gotoxy(60, 12);
                Console.Write("Role: " + R[idx]);

                gotoxy(x, y);
                Console.Write(CYN + "[1] FLIGHT OPS" + RST);
                gotoxy(x, y + 1);
                Console.Write(GRN + "[2] ENGINEERING" + RST);
                gotoxy(x, y + 2);
                Console.Write(MGD + "[3] SCIENCE" + RST);
                gotoxy(x, y + 3);
                Console.Write(BL + "[4] HR" + RST);
                gotoxy(x, y + 4);
                Console.Write(YLW + "[5] ROVER OPS" + RST);
                gotoxy(x, y + 5);
                Console.Write(WHT + "[6] CAREER CENTER" + RST);

                if (R[idx] == "admin")
                {
                    gotoxy(x, y + 7);
                    Console.Write(RD + "[9] ADMIN PANEL" + RST);
                }
                else
                {
                    gotoxy(x, y + 7);
                    Console.Write(GRA + "[Locked] Admin Only" + RST);
                }

                gotoxy(x, y + 9);
                Console.Write("[0] LOGOUT");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '1')
                    dashboard_Flight(U, R, idx, mName, mCode, mDate, mVehicle, mStatus, mBudget, mReq, mCost, ref mCount, ref Budget, iName, iCost, iCount, lAction, ref lCount);
                else if (c == '2')
                    dashboard_Eng(iName, iCat, iQty, iUnit, iCost, ref iCount, lAction, ref lCount);
                else if (c == '3')
                    dashboard_Science(pName, pType, pDist, pGrav, pAtm, ref pCount, eName, eDist, eType, eHabitable, ref eCount, lAction, ref lCount);
                else if (c == '4')
                    dashboard_HR(aName, aRank, aStatus, ref aCount);
                else if (c == '5')
                    ops_RoverGame();
                else if (c == '6')
                    career_Menu(U[idx], hU, hR, hE, hS, hN, hEd, ref hC, lAction, ref lCount);
                else if (c == '9' && R[idx] == "admin")
                    dashboard_Admin(U, P, R, D, ref uC, hU, hR, hE, hS, hN, hEd, ref hC, mName, mStatus, mDate, mBudget, mReq, mCost, ref mCount, ref Budget, aName, aRank, aStatus, ref aCount, lAction, ref lCount);
                else if (c == '0')
                {
                    idx = -1;
                    stay = false;
                }
            }
        }

        static void dashboard_Flight(string[] U, string[] R, int idx,
                      string[] mName, string[] mCode, string[] mDate, string[] mVehicle, string[] mStatus, double[] mBudget, string[] mReq, double[] mCost, ref int mCount, ref double AgencyBudget,
                      string[] iName, double[] iCost, int iCount,
                      string[] lAction, ref int lCount)
        {
            while (true)
            {
                drawLogo(false);
                drawBox(10, 11, 80, 12);
                gotoxy(35, 12);
                Console.Write(CYN + "FLIGHT OPERATIONS" + RST);
                gotoxy(20, 14);
                Console.Write("[1] Mission Manifest");
                gotoxy(20, 15);
                Console.Write("[2] Launch Simulation");
                gotoxy(20, 16);
                Console.Write("[3] Docking Sequence");
                gotoxy(20, 17);
                Console.Write("[4] Request Mission");
                gotoxy(20, 18);
                Console.Write("[5] Admin Cancel Mission");
                gotoxy(20, 20);
                Console.Write("[0] Back");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '0')
                    break;
                if (c == '1')
                    flight_Manifest(mName, mCode, mDate, mVehicle, mStatus, mReq, ref mCount);
                if (c == '2')
                {
                    if (R[idx] == "guest")
                    {
                        Console.Clear();
                        Console.Write(RD + "Access Denied. Guests cannot launch." + RST);
                        pause();
                    }
                    else
                        sim_Launch(mName, mVehicle, mStatus, mReq, mCost, ref mCount, AgencyBudget, lAction, ref lCount, mDate);
                }
                if (c == '3')
                    sim_Docking(lAction, ref lCount);
                if (c == '4')
                {
                    if (R[idx] == "guest")
                    {
                        Console.Clear();
                        Console.Write(RD + "Access Denied. Guests cannot plan missions." + RST);
                        pause();
                    }
                    else
                        flight_Request(U[idx], mName, mCode, mDate, mVehicle, mStatus, mBudget, mReq, mCost, ref mCount, iName, iCost, iCount, lAction, ref lCount, AgencyBudget);
                }
                if (c == '5')
                {
                    if (R[idx] == "admin") flight_DeleteMission(mName, mStatus, mDate, mReq, mCost, ref mCount);
                    else { Console.Clear(); Console.Write(RD + "Unauthorized. Admin only." + RST); pause(); }
                }
            }
        }

        static void dashboard_Eng(string[] iName, string[] iCat, double[] iQty, string[] iUnit, double[] iCost, ref int iCount, string[] lAction, ref int lCount)
        {
            while (true)
            {
                drawLogo(false);
                drawBox(10, 11, 80, 12);
                gotoxy(35, 12);
                Console.Write(GRN + "ENG" + RST);
                gotoxy(20, 14);
                Console.Write("[1] Inventory");
                gotoxy(20, 15);
                Console.Write("[2] Rover Builder");
                gotoxy(20, 16);
                Console.Write("[3] Add Item");
                gotoxy(20, 17);
                Console.Write("[4] Delete Item");
                gotoxy(20, 18);
                Console.Write("[5] Back");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '1')
                    eng_Inventory(iName, iCat, iQty, iCost, ref iCount);
                if (c == '2')
                    eng_RoverBuilder(lAction, ref lCount);
                if (c == '3')
                    eng_AddInventory(iName, iCat, iQty, iUnit, iCost, ref iCount);
                if (c == '4')
                    eng_DeleteInventory(iName, iCat, iQty, iUnit, iCost, ref iCount);
                if (c == '5')
                    break;
            }
        }

        static void dashboard_Science(string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount,
                       string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount,
                       string[] lAction, ref int lCount)
        {
            while (true)
            {
                drawLogo(false);
                drawBox(10, 11, 80, 13);
                gotoxy(35, 12);
                Console.Write(MGD + "SCIENCE" + RST);
                gotoxy(20, 14);
                Console.Write("[1] Planets");
                gotoxy(20, 15);
                Console.Write("[2] Exoplanets");
                gotoxy(20, 16);
                Console.Write("[3] Decrypt");
                gotoxy(20, 17);
                Console.Write("[4] Discover Planet");
                gotoxy(20, 18);
                Console.Write("[5] Discover Exoplanet");
                gotoxy(20, 19);
                Console.Write("[6] Delete Planet");
                gotoxy(20, 20);
                Console.Write("[7] Delete Exoplanet");
                gotoxy(20, 21);
                Console.Write("[8] Back");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '8')
                    break;
                if (c == '1')
                    sci_Planets(pName, pType, pDist, pGrav, pAtm, ref pCount);
                if (c == '2')
                    sci_Exoplanets(eName, eDist, eType, eHabitable, ref eCount);
                if (c == '3')
                    sci_Decrypt(lAction, ref lCount);
                if (c == '4')
                    sci_AddPlanet(pName, pType, pDist, pGrav, pAtm, ref pCount);
                if (c == '5')
                    sci_AddExoplanet(eName, eDist, eType, eHabitable, ref eCount);
                if (c == '6')
                    sci_DeletePlanet(pName, pType, pDist, pGrav, pAtm, ref pCount);
                if (c == '7')
                    sci_DeleteExoplanet(eName, eDist, eType, eHabitable, ref eCount);
            }
        }

        static void dashboard_HR(string[] aName, string[] aRank, string[] aStatus, ref int aCount)
        {
            while (true)
            {
                drawLogo(false);
                drawBox(10, 11, 80, 10);
                gotoxy(35, 12);
                Console.Write(BL + "HUMAN RESOURCES" + RST);
                gotoxy(20, 14);
                Console.Write("[1] Astronaut Roster");
                gotoxy(20, 15);
                Console.Write("[2] Recruitment");
                gotoxy(20, 17);
                Console.Write("[0] Back");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '0')
                    break;
                if (c == '1')
                    hr_Roster(aName, aRank, aStatus, ref aCount);
                if (c == '2')
                    hr_Recruit(aName, aRank, aStatus, ref aCount);
            }
        }

        static void dashboard_Admin(string[] U, string[] P, string[] R, string[] D, ref int uC,
                     string[] hU, string[] hR, string[] hE, string[] hS, string[] hN, string[] hEd, ref int hC,
                     string[] mName, string[] mStatus, string[] mDate, double[] mBudget, string[] mReq, double[] mCost, ref int mCount, ref double Budget,
                     string[] aName, string[] aRank, string[] aStatus, ref int aCount,
                     string[] lAction, ref int lCount)
        {
            while (true)
            {
                drawLogo(false);
                drawBox(10, 11, 80, 12);
                gotoxy(35, 12);
                Console.Write(RD + "ADMINISTRATOR" + RST);
                gotoxy(20, 14);
                Console.Write("[1] Hiring Decisions");
                gotoxy(20, 15);
                Console.Write("[2] Personnel Mgmt");
                gotoxy(20, 16);
                Console.Write("[3] Mission Funding App");
                gotoxy(20, 17);
                Console.Write("[4] View System Logs");
                gotoxy(20, 19);
                Console.Write("[0] Back");

                char c = Console.ReadKey(true).KeyChar;
                if (c == '0')
                    break;
                if (c == '1')
                    admin_Hiring(U, P, R, D, uC, hU, hR, hE, hS, hN, hEd, ref hC, aName, aRank, aStatus, ref aCount, lAction, ref lCount);
                if (c == '2')
                    admin_Personnel(U, P, R, D, ref uC, lAction, ref lCount);
                if (c == '3')
                    admin_Missions(mName, mStatus, mDate, mBudget, mReq, ref mCount, ref Budget, lAction, ref lCount);
                if (c == '4')
                {
                    Console.Clear();
                    Console.WriteLine("SYSTEM LOGS");
                    for (int i = 0; i < lCount; i++)
                        Console.WriteLine(lAction[i]);
                    pause();
                }
            }
        }

        // Internal Features
        static void flight_Manifest(string[] N, string[] C, string[] D, string[] V, string[] S, string[] Req, ref int Cnt)
        {
            Console.Clear();
            Console.WriteLine(YLW + "   NASA MISSION MANIFEST DATABASE" + RST);
            Console.WriteLine(string.Format("{0,-4}{1,-10}{2,-15}{3,-20}{4,-15}{5}", "ID", "CODE", "DATE", "NAME", "STATUS", "REQUESTER"));
            Console.WriteLine("------------------------------------------------------------------------------------");
            for (int i = 0; i < Cnt; i++)
            {
                if (string.IsNullOrEmpty(N[i]))
                    continue;
                string color = (S[i] == "Success" ? GRN : (S[i] == "Failure" ? RD : (S[i] == "Planned" ? CYN : YLW)));
                Console.WriteLine(string.Format("{0,-4}{1,-10}{2,-15}{3,-20}{4}{5,-15}{6}{7}", i + 1, C[i], D[i], N[i], color, S[i], RST, Req[i]));
            }
            pause();
        }

        static void sim_Launch(string[] N, string[] V, string[] S, string[] Req, double[] Cost, ref int Cnt, double AgencyBudget, string[] lAction, ref int lCount, string[] Date)
        {
            Console.Clear();
            if (Cnt == 0) { Console.Write(RD + "No missions available to launch. Create one first." + RST); pause(); return; }
            int id = getInt("LAUNCH. ID(1-" + Cnt + "): ", 1, Cnt);
            int idx = id - 1;

            if (S[idx] == "Pending")
            {
                Console.Write(RD + "\n   ERROR: Mission not approved/funded by Admin yet." + RST);
                pause();
                return;
            }

            Console.WriteLine("Launching " + N[idx] + "...");
            Thread.Sleep(500);
            string[] sys = { "Fuel", "Guidance", "Comms", "Telemetry" };
            Random rand = new Random();
            foreach (string s in sys)
            {
                Console.Write(s + "... ");
                Thread.Sleep(300);
                if (rand.Next(10) == 0) // 10% failure chance
                {
                    Console.WriteLine(RD + "FAIL" + RST);
                    S[idx] = "Failure";
                    addLog("Launch Failure: " + N[idx], lAction, ref lCount);
                    saveMissions(Cnt, N, S, Req, Cost, AgencyBudget, Date);
                    return;
                }
                Console.WriteLine(GRN + "GO" + RST);
            }
            Console.WriteLine(GRN + "LIFTOFF! SUCCESSFUL ORBITAL INSERTION." + RST);
            S[idx] = "Success";
            addLog("Launch Success: " + N[idx], lAction, ref lCount);
            saveMissions(Cnt, N, S, Req, Cost, AgencyBudget, Date);
            pause();
        }

        static void sim_Docking(string[] lAction, ref int lCount)
        {
            Console.Clear();
            Console.WriteLine("INITIATING DOCKING SEQUENCE WITH ISS...");
            Thread.Sleep(1000);
            drawBox(20, 5, 40, 10);
            gotoxy(22, 6);
            Console.Write("Target: ISS Docking Port 2");
            gotoxy(22, 8);
            Console.Write("Speed: 0.1 m/s");
            gotoxy(22, 9);
            Console.Write("Alignment: Computing...");
            Thread.Sleep(1000);
            Random rand = new Random();
            if (rand.Next(10) < 8)
            {
                gotoxy(22, 11);
                Console.Write(GRN + "DOCKING SUCCESSFUL. HARD CAPTURE CONFIRMED." + RST);
                addLog("Docking Success", lAction, ref lCount);
            }
            else
            {
                gotoxy(22, 11);
                Console.Write(RD + "DOCKING FAILED. RETREATING TO SAFE DISTANCE." + RST);
                addLog("Docking Failure", lAction, ref lCount);
            }
            pause();
        }

        static void flight_Request(string user, string[] mName, string[] mCode, string[] mDate, string[] mVehicle, string[] mStatus, double[] mBudget, string[] mReq, double[] mCost, ref int mCount, string[] iName, double[] iCost, int iCount, string[] lAction, ref int lCount, double AgencyBudget)
        {
            if (mCount >= MAX_MISSIONS) { Console.Write("DB Full"); pause(); return; }
            Console.Clear();
            drawBox(5, 5, 60, 20);
            gotoxy(25, 6);
            Console.Write(CYN + "MISSION PLANNING WIZARD" + RST);

            gotoxy(8, 8);
            string name = getLine("Mission Name: ");
            gotoxy(8, 10);
            string vehicle = getLine("Launch Vehicle (e.g., Falcon 9): ");

            gotoxy(8, 12);
            Console.WriteLine("Select Primary Payload from Inventory:");
            for (int i = 0; i < iCount; i++)
            {
                gotoxy(10, 13 + i);
                Console.Write($"[{i + 1}] {iName[i]} (${iCost[i]}B)");
                if (i > 3) break; // Limit list size
            }
            gotoxy(8, 18);
            int payId = getInt("Payload ID (0 to skip): ", 0, iCount);

            double totalCost = 0.5; // Base launch cost
            if (payId > 0) totalCost += iCost[payId - 1];

            gotoxy(8, 20);
            Console.Write(YLW + "Estimated Cost: $" + totalCost + "B" + RST);
            gotoxy(8, 22);
            Console.Write("Submit Request? (Y/N): ");
            char c = Console.ReadKey(true).KeyChar;
            if (char.ToLower(c) == 'y')
            {
                string datStr = DateTime.Now.ToString("yyyy-MM-dd");

                mName[mCount] = name;
                mCode[mCount] = "REQ-" + (mCount + 100);
                mDate[mCount] = datStr;
                mVehicle[mCount] = vehicle;
                mStatus[mCount] = "Pending";
                mBudget[mCount] = totalCost;
                mCost[mCount] = totalCost;
                mReq[mCount] = user;
                mCount++;

                addLog("Mission Requested: " + name, lAction, ref lCount);
                saveMissions(mCount, mName, mStatus, mReq, mCost, AgencyBudget, mDate);
                Console.Write("\n   " + GRN + "MISSION REQUEST SUBMITTED." + RST + " Waiting for Admin Funding Approval.");
            }
            pause();
        }

        static void flight_DeleteMission(string[] mName, string[] mStatus, string[] mDate, string[] mReq, double[] mCost, ref int mCount)
        {
            Console.Clear();
            if (mCount == 0) { Console.Write(RD + "Manifest Empty." + RST); pause(); return; }
            int id = getInt("DELETE MISSION. Mission IDs(1-" + mCount + "): ", 1, mCount);
            int i = id - 1;
            Console.Write("Deleting " + mName[i] + "... ");
            for (int k = i; k < mCount - 1; k++)
            {
                mName[k] = mName[k + 1]; mStatus[k] = mStatus[k + 1]; mDate[k] = mDate[k + 1]; mReq[k] = mReq[k + 1]; mCost[k] = mCost[k + 1];
            }
            mCount--;
            Console.Write(GRN + "Eliminated." + RST);
            pause();
        }

        static void eng_Inventory(string[] iName, string[] iCat, double[] iQty, double[] iCost, ref int iCount)
        {
            Console.Clear();
            Console.WriteLine("INVENTORY REPOSITORY");
            Console.WriteLine(string.Format("{0,-20}{1,-15}{2,-10}{3}", "NAME", "CATEGORY", "QTY", "EST. COST($B)"));
            for (int i = 0; i < iCount; i++)
            {
                Console.WriteLine(string.Format("{0,-20}{1,-15}{2,-10}{3}", iName[i], iCat[i], iQty[i], iCost[i]));
            }
            pause();
        }

        static void eng_RoverBuilder(string[] lAction, ref int lCount)
        {
            Console.Clear();
            string[] comps = { "Chassis", "Wheels", "Camera", "Arm", "RTG" };
            double[] weights = { 100.0, 50.0, 5.0, 25.0, 45.0 };
            double totalWeight = 0;

            Console.WriteLine(CYN + "ROVER ASSEMBLY INTERFACE" + RST);
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Add {comps[i]} ({weights[i]}kg)? (Y/N): ");
                char c = Console.ReadKey(true).KeyChar;
                Console.WriteLine();
                if (char.ToLower(c) == 'y')
                {
                    totalWeight += weights[i];
                    Console.WriteLine(GRN + comps[i] + " Integrated." + RST);
                }
            }
            Console.WriteLine(YLW + $"\nAssembly Complete. Total Mass: {totalWeight}kg" + RST);
            addLog("Rover Assembled", lAction, ref lCount);
            pause();
        }

        static void eng_DeleteInventory(string[] iName, string[] iCat, double[] iQty, string[] iUnit, double[] iCost, ref int iCount)
        {
            Console.Clear();
            if (iCount == 0) { Console.Write(RD + "Inventory Empty." + RST); pause(); return; }
            int id = getInt("DELETE COMPONENT. IDs(1-" + iCount + "): ", 1, iCount);
            int i = id - 1;
            Console.Write("Removing " + iName[i] + "... ");
            for (int k = i; k < iCount - 1; k++)
            {
                iName[k] = iName[k + 1]; iCat[k] = iCat[k + 1]; iQty[k] = iQty[k + 1]; iUnit[k] = iUnit[k + 1]; iCost[k] = iCost[k + 1];
            }
            iCount--;
            saveInventory(iCount, iName, iCat, iQty, iUnit, iCost);
            Console.Write(GRN + "Updated." + RST);
            pause();
        }

        static void eng_AddInventory(string[] names, string[] cats, double[] qtys, string[] units, double[] costs, ref int count)
        {
            if (count >= MAX_INVENTORY)
            {
                Console.Write("Database is Full. Press any key...");
                Console.ReadKey(true);
                return;
            }
            Console.Clear();
            Console.WriteLine("ADD COMPONENT\n");
            names[count] = getLine("Name: ");
            cats[count] = getLine("Category (Propulsion/Structure/Power): ");
            qtys[count] = getDouble("Quantity: ", 1, 10000);
            units[count] = getLine("Unit (kg/box/pcs): ");
            costs[count] = getDouble("Unit Cost ($M): ", 0.001, 100.0);
            count++;
            saveInventory(count, names, cats, qtys, units, costs);
            Console.Write(GRN + "Item Added. Press any key to return..." + RST);
            Console.ReadKey(true);
        }

        static void sci_Planets(string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount)
        {
            Console.Clear();
            Console.WriteLine("SOLAR SYSTEM PLANETS");
            Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-10}{3,-10}{4}", "NAME", "TYPE", "DIST(AU)", "GRAV(m/s2)", "ATMOSPHERE"));
            for (int i = 0; i < pCount; i++)
            {
                if (string.IsNullOrEmpty(pName[i])) continue;
                Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-10}{3,-10}{4}", pName[i], pType[i], pDist[i], pGrav[i], pAtm[i]));
            }
            pause();
        }

        static void sci_Exoplanets(string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount)
        {
            Console.Clear();
            Console.WriteLine("EXOPLANETS");
            Console.WriteLine(string.Format("{0,-20}{1,-15}{2,-10}{3}", "NAME", "TYPE", "DIST", "HABITABLE"));
            for (int i = 0; i < eCount; i++)
            {
                Console.WriteLine(string.Format("{0,-20}{1,-15}{2,-10}{3}", eName[i], eType[i], eDist[i], (eHabitable[i] ? (GRN + "YES" + RST) : (RD + "NO" + RST))));
            }
            pause();
        }

        static void sci_Decrypt(string[] lAction, ref int lCount)
        {
            Console.Clear();
            Console.WriteLine(CYN + "DECRYPTING ALIEN TRANSMISSION..." + RST);
            Thread.Sleep(1000);
            string m = "Lqydvlrq lpylqhqwh. Suhsduh iru frqwdfw."; // Caesar +3 for "Invasion imminente. Prepare for contact."
            Console.WriteLine("Signal Received: " + m);
            Console.Write("Attempting to decode");
            for (int i = 0; i < 3; i++) { Thread.Sleep(500); Console.Write("."); }
            Console.WriteLine();

            // Decrypt logic
            string res = "";
            foreach (char c in m)
            {
                if (char.IsLetter(c))
                {
                    char b = char.IsUpper(c) ? 'A' : 'a';
                    res += (char)(((c - b - 3 + 26) % 26) + b);
                }
                else
                {
                    res += c;
                }
            }
            Console.WriteLine(RD + "DECODED MESSAGE: " + res + RST);
            addLog("Decrypted Alien Signal", lAction, ref lCount);
            pause();
        }

        static void sci_AddPlanet(string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount)
        {
            if (pCount >= MAX_PLANETS) { Console.Write("DB Full."); pause(); return; }
            Console.Clear();
            Console.WriteLine("DISCOVER NEW PLANET");
            pName[pCount] = getLine("Name: ");
            pType[pCount] = getLine("Type (Gas/Rock/Ice): ");
            pDist[pCount] = getDouble("Dist from Sun (AU): ", 0.1, 1000.0);
            pGrav[pCount] = getDouble("Gravity (m/s2): ", 0.1, 100.0);
            pAtm[pCount] = getLine("Atmosphere composition: ");
            pCount++;
            savePlanets(pCount, pName, pType, pDist, pGrav, pAtm);
            Console.Write(GRN + "Planet Cataloged." + RST);
            pause();
        }

        static void sci_AddExoplanet(string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount)
        {
            if (eCount >= MAX_PLANETS) { Console.Write("DB Full."); pause(); return; }
            Console.Clear();
            Console.WriteLine("DISCOVER EXOPLANET");
            eName[eCount] = getLine("Name: ");
            eDist[eCount] = getDouble("Dist (Light Years): ", 1.0, 10000.0);
            eType[eCount] = getLine("Type: ");
            eHabitable[eCount] = (getInt("Habitable? (1=Yes, 0=No): ", 0, 1) == 1);
            eCount++;
            saveExoplanets(eCount, eName, eDist, eType, eHabitable);
            Console.Write(GRN + "Discovery Logged." + RST);
            pause();
        }

        static void sci_DeletePlanet(string[] pName, string[] pType, double[] pDist, double[] pGrav, string[] pAtm, ref int pCount)
        {
            Console.Clear();
            if (pCount == 0) { Console.Write(RD + "Database Empty." + RST); pause(); return; }
            int id = getInt("DELETE PLANET. ID(1-" + pCount + "): ", 1, pCount);
            int i = id - 1;
            Console.Write("Deleting " + pName[i] + "... ");
            for (int k = i; k < pCount - 1; k++)
            {
                pName[k] = pName[k + 1]; pType[k] = pType[k + 1]; pDist[k] = pDist[k + 1]; pGrav[k] = pGrav[k + 1]; pAtm[k] = pAtm[k + 1];
            }
            pCount--;
            Console.Write(GRN + "Deleted." + RST);
            pause();
        }

        static void sci_DeleteExoplanet(string[] eName, double[] eDist, string[] eType, bool[] eHabitable, ref int eCount)
        {
            Console.Clear();
            if (eCount == 0) { Console.Write(RD + "Database Empty." + RST); pause(); return; }
            int id = getInt("DELETE NOVELTY. ID(1-" + eCount + "): ", 1, eCount);
            int i = id - 1;
            Console.Write("Deleting " + eName[i] + "... ");
            for (int k = i; k < eCount - 1; k++)
            {
                eName[k] = eName[k + 1]; eType[k] = eType[k + 1]; eDist[k] = eDist[k + 1]; eHabitable[k] = eHabitable[k + 1];
            }
            eCount--;
            Console.Write(GRN + "Deleted." + RST);
            pause();
        }

        static void hr_Roster(string[] aName, string[] aRank, string[] aStatus, ref int aCount)
        {
            Console.Clear();
            Console.WriteLine("ASTRONAUT CORPS");
            Console.WriteLine(string.Format("{0,-20}{1,-15}{2}", "NAME", "RANK", "STATUS"));
            for (int i = 0; i < aCount; i++)
            {
                if (string.IsNullOrEmpty(aName[i])) continue;
                string c = aStatus[i] == "Active" ? GRN : YLW;
                Console.WriteLine(string.Format("{0,-20}{1,-15}{2}{3}{4}", aName[i], aRank[i], c, aStatus[i], RST));
            }
            pause();
        }

        static void hr_Recruit(string[] aName, string[] aRank, string[] aStatus, ref int aCount)
        {
            if (aCount >= MAX_ASTRO) { Console.Write("Roster Full."); pause(); return; }
            Console.Clear();
            Console.WriteLine("NEW ASTRONAUT RECRUITMENT");
            aName[aCount] = getLine("Full Name: ");
            aRank[aCount] = getLine("Rank/Specialty: ");
            aStatus[aCount] = "Training";
            aCount++;
            saveAstronauts(aCount, aName, aRank, aStatus);
            Console.Write(GRN + "Recruit added to training program." + RST);
            pause();
        }

        static void admin_Hiring(string[] U, string[] P, string[] R, string[] D, int uC, string[] hU, string[] hR, string[] hE, string[] hS, string[] hN, string[] hEd, ref int hC, string[] aName, string[] aRank, string[] aStatus, ref int aCount, string[] lAction, ref int lCount)
        {
            Console.Clear();
            Console.WriteLine("CANDIDATE REVIEW");
            Console.WriteLine(string.Format("{0,-5}{1,-15}{2,-15}{3,-10}{4}", "ID", "USER", "ROLE", "EXP(Yrs)", "STATUS"));
            for (int i = 0; i < hC; i++)
                if (hS[i] == "Pending")
                    Console.WriteLine(string.Format("{0,-5}{1,-15}{2,-15}{3,-10}{4}", i + 1, hU[i], hR[i], hE[i], hS[i]));

            int id = getInt("\nApprove ID (0 to cancel): ", 0, hC);
            if (id == 0) return;
            int idx = id - 1;
            hS[idx] = "Approved";

            for (int k = 0; k < uC; k++)
            {
                if (U[k] == hU[idx])
                {
                    R[k] = hR[idx];
                    saveUsers(U, P, R, D, uC);
                    if (hR[idx] == "astronaut" && aCount < MAX_ASTRO)
                    {
                        aName[aCount] = hN[idx];
                        aRank[aCount] = "Rookie";
                        aStatus[aCount] = "Training";
                        aCount++;
                        saveAstronauts(aCount, aName, aRank, aStatus);
                    }
                    addLog("Hired: " + hU[idx] + " as " + hR[idx], lAction, ref lCount);
                    Console.Write(GRN + "Candidate Approved & Role Updated." + RST);
                    saveHires(hU, hR, hE, hS, hN, hEd, hC);
                    pause();
                    return;
                }
            }
        }

        static void admin_Personnel(string[] U, string[] P, string[] R, string[] D, ref int uC, string[] lA, ref int lC)
        {
            Console.Clear();
            Console.WriteLine("PERSONNEL DIRECTORY");
            Console.WriteLine(string.Format("{0,-5}{1,-15}{2}", "ID", "USER", "ROLE"));
            for (int i = 0; i < uC; i++)
                Console.WriteLine(string.Format("{0,-5}{1,-15}{2}", i + 1, U[i], R[i]));

            Console.Write("\n[E] Edit Role  [D] Delete User  [B] Back: ");
            char c = Console.ReadKey(true).KeyChar;
            if (char.ToLower(c) == 'b') return;

            int id = getInt("\nID: ", 1, uC);
            int iIdx = id - 1;

            if (char.ToLower(c) == 'e')
            {
                Console.Write("New Role: ");
                R[iIdx] = getLine("");
                addLog("Updated Role: " + U[iIdx], lA, ref lC);
                saveUsers(U, P, R, D, uC);
            }
            if (char.ToLower(c) == 'd')
            {
                if (U[iIdx] == "themystery") { Console.Write(RD + "Cannot delete SuperAdmin." + RST); pause(); return; }
                addLog("Deleted User: " + U[iIdx], lA, ref lC);
                for (int k = iIdx; k < uC - 1; k++) { U[k] = U[k + 1]; P[k] = P[k + 1]; R[k] = R[k + 1]; D[k] = D[k + 1]; }
                uC--;
                saveUsers(U, P, R, D, uC);
            }
            pause();
        }

        static void admin_Missions(string[] mName, string[] mStatus, string[] mDate, double[] mBudget, string[] mReq, ref int mCount, ref double Budget, string[] lA, ref int lC)
        {
            Console.Clear();
            Console.WriteLine($"MISSION FUNDING | Agency Budget: ${Budget}B");
            Console.WriteLine(string.Format("{0,-5}{1,-20}{2,-10}{3}", "ID", "NAME", "COST", "STATUS"));
            for (int i = 0; i < mCount; i++)
                if (mStatus[i] == "Pending")
                    Console.WriteLine(string.Format("{0,-5}{1,-20}${2,-9}{3}", i + 1, mName[i], mBudget[i], mStatus[i]));

            int id = getInt("\nApprove ID (0 to cancel): ", 0, mCount);
            if (id == 0) return;
            int iIdx = id - 1;

            if (Budget >= mBudget[iIdx])
            {
                Budget -= mBudget[iIdx];
                mStatus[iIdx] = "Planned";
                addLog("Funded Mission: " + mName[iIdx], lA, ref lC);
                saveMissions(mCount, mName, mStatus, mReq, mBudget, Budget, mDate);
            }
            else
                Console.Write(RD + "Insufficient Funds." + RST);
            pause();
        }

        static void ops_RoverGame()
        {
            int rx = 2, ry = 2;
            int score = 0;
            Random rand = new Random();
            int sx = rand.Next(8), sy = rand.Next(8);
            int cx = rand.Next(8), cy = rand.Next(8);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"ROVER OPS | Science: {score} | Q to Exit | WASD to Move");
                Console.WriteLine(GRN + "S = Science Sample  " + RD + "X = Crater\n" + RST);
                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        if (x == rx && y == ry) Console.Write("R ");
                        else if (x == sx && y == sy) Console.Write("S ");
                        else if (x == cx && y == cy) Console.Write("X ");
                        else Console.Write(". ");
                    }
                    Console.WriteLine();
                }
                if (rx == sx && ry == sy) { score++; sx = rand.Next(8); sy = rand.Next(8); }
                if (rx == cx && ry == cy) { Console.Write(RD + "\nCRASHED INTO CRATER! MISSION TERMINATED." + RST); pause(); return; }

                char c = Console.ReadKey(true).KeyChar;
                if (c == 'q') return;
                if (c == 'w' && ry > 0) ry--;
                if (c == 's' && ry < 7) ry++;
                if (c == 'a' && rx > 0) rx--;
                if (c == 'd' && rx < 7) rx++;
            }
        }

        static void career_Menu(string uName, string[] hU, string[] hR, string[] hE, string[] hS, string[] hN, string[] hEd, ref int hC, string[] lA, ref int lC)
        {
            Console.Clear();
            Console.WriteLine("INTERNAL CAREER PORTAL");
            if (hC >= MAX_HIRES) { Console.Write("Portal Closed presently."); pause(); return; }

            for (int i = 0; i < hC; i++)
            {
                if (hU[i] == uName && hS[i] == "Pending")
                {
                    Console.Write(YLW + "You already have a pending application." + RST);
                    pause();
                    return;
                }
            }

            hN[hC] = getLine("Full Name: ");
            hEd[hC] = getLine("Education/Degree: ");
            hE[hC] = getLine("Years Experience: ");
            // Roles
            Console.WriteLine("Available Roles: 1. engineer  2. scientist  3. astronaut");
            int r = getInt("Select Role (1-3): ", 1, 3);
            hR[hC] = r == 1 ? "engineer" : (r == 2 ? "scientist" : "astronaut");
            hU[hC] = uName;
            hS[hC] = "Pending";
            hC++;

            addLog("Submitted Application: " + uName, lA, ref lC);
            saveHires(hU, hR, hE, hS, hN, hEd, hC);
            Console.Write(GRN + "Application Submitted! Under Review." + RST);
            pause();
        }

        static int validateLogin(string u, string p, string[] U, string[] P, int C, string[] lA, ref int lC)
        {
            for (int i = 0; i < C; i++)
            {
                if (U[i] == u && P[i] == p) return i;
            }
            addLog("Failed Login: " + u, lA, ref lC);
            return -1;
        }

        static bool registerUser(string u, string p, string[] U, string[] P, string[] R, string[] D, ref int C, string[] lA, ref int lC)
        {
            // Checks credentials format
            if (!isValidUsername(u) || !isValidPassword(p))
            {
                return false;
            }
            // Checks if database is full
            if (C >= MAX_USERS)
            {
                Console.Write("\n   " + RD + "Database is Full." + RST);
                return false;
            }

            // Checks for  already registered usernames
            for (int i = 0; i < C; i++)
            {
                if (U[i] == u)
                {
                    Console.Write("\n   " + RD + "USERNAME TAKEN." + RST);
                    return false;
                }
            }

            // If all checks all passed then passes the entered credentials to credential arrays to save
            U[C] = u;
            P[C] = p;
            R[C] = "visitor"; // New users will be visitors until apply for job and get hired
            D[C] = "GEN";
            C++;
            addLog("New Visitor Registered: " + u, lA, ref lC);
            saveUsers(U, P, R, D, C);
            return true;
        }

        static void addLog(string action, string[] log_Action, ref int logCount)
        {
            if (logCount < MAX_LOGS)
            {
                string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                log_Action[logCount] = $"[{ts}] {action}";
                logCount++;
                saveLogs(logCount, log_Action);
            }
        }

        static void saveAstronauts(int C, string[] N, string[] R, string[] S)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_astro.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++) w.WriteLine($"{N[i]}|{R[i]}|{S[i]}");
                }
            }
            catch { }
        }

        static void loadAstronauts(ref int C, string[] N, string[] R, string[] S)
        {
            if (!File.Exists("horizon_astro.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_astro.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_ASTRO; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 3)
                            {
                                N[i] = parts[0]; R[i] = parts[1]; S[i] = parts[2];
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void saveInventory(int C, string[] N, string[] Cat, double[] Q, string[] U, double[] K)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_inv.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++) w.WriteLine($"{N[i]}|{Cat[i]}|{Q[i]}|{U[i]}|{K[i]}");
                }
            }
            catch { }
        }

        static void loadInventory(ref int C, string[] N, string[] Cat, double[] Q, string[] U, double[] K)
        {
            if (!File.Exists("horizon_inv.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_inv.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_INVENTORY; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 5)
                            {
                                N[i] = parts[0]; Cat[i] = parts[1];
                                if (double.TryParse(parts[2], out double q)) Q[i] = q;
                                U[i] = parts[3];
                                if (double.TryParse(parts[4], out double k)) K[i] = k;
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void savePlanets(int C, string[] N, string[] T, double[] D, double[] G, string[] A)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_planets.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++) w.WriteLine($"{N[i]}|{T[i]}|{D[i]}|{G[i]}|{A[i]}");
                }
            }
            catch { }
        }

        static void loadPlanets(ref int C, string[] N, string[] T, double[] D, double[] G, string[] A)
        {
            if (!File.Exists("horizon_planets.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_planets.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_PLANETS; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 5)
                            {
                                N[i] = parts[0]; T[i] = parts[1];
                                if (double.TryParse(parts[2], out double d)) D[i] = d;
                                if (double.TryParse(parts[3], out double g)) G[i] = g;
                                A[i] = parts[4];
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        static void saveExoplanets(int C, string[] N, double[] D, string[] T, bool[] H)
        {
            try
            {
                using (StreamWriter w = new StreamWriter("horizon_exo.txt"))
                {
                    w.WriteLine(C);
                    for (int i = 0; i < C; i++) w.WriteLine($"{N[i]}|{D[i]}|{T[i]}|{(H[i] ? "1" : "0")}");
                }
            }
            catch { }
        }

        static void loadExoplanets(ref int C, string[] N, double[] D, string[] T, bool[] H)
        {
            if (!File.Exists("horizon_exo.txt")) return;
            try
            {
                using (StreamReader r = new StreamReader("horizon_exo.txt"))
                {
                    if (int.TryParse(r.ReadLine(), out int cnt))
                    {
                        C = 0;
                        for (int i = 0; i < cnt && i < MAX_PLANETS; i++)
                        {
                            string line = r.ReadLine();
                            if (line == null) break;
                            string[] parts = line.Split('|');
                            if (parts.Length >= 4)
                            {
                                N[i] = parts[0];
                                if (double.TryParse(parts[1], out double d)) D[i] = d;
                                T[i] = parts[2];
                                H[i] = (parts[3] == "1");
                                C++;
                            }
                        }
                    }
                }
            }
            catch { }
        }
    }
}
