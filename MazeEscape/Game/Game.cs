using MazeEscape.GameObjects;
using MazeEscape.Managers;
using MazeEscape.Properties;
using MazeEscape.Enums;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MazeEscape.UI;
using System;

namespace MazeEscape.Game
{
    internal class Game
    {
        // Game Objects
        Player player;
        Gun gun;
        List<Enemy> enemies;
        List<Bullet> playerBullets;
        List<Bullet> gunBullets;
        List<Bomb> bombs;
        List<Coin> coins;
        List<AmmoCrate> ammoCrates;
        List<Item> items;
        List<Rectangle> walls;

        // Managers
        InputManager inputManager;
        CollisionManager collisionManager;
        LevelManager levelManager;

        // Form & Timer
        Form form;
        Timer gameTimer;

        // Cooldowns
        int shootCooldown = 0;
        int fireTimer = 0;
        int bombSpawnTimer = 0;
        int enemyDamageCooldown = 0;

        // UI
        Label lblScore;
        Label lblBullets;
        ProgressBar pbHealth;
        public Game(Form form, Timer gameTimer)
        {
            this.form = form;
            this.gameTimer = gameTimer;

            enemies = new List<Enemy>();
            playerBullets = new List<Bullet>();
            gunBullets = new List<Bullet>();
            bombs = new List<Bomb>();
            coins = new List<Coin>();
            ammoCrates = new List<AmmoCrate>();
            items = new List<Item>();
            walls = new List<Rectangle>();

            inputManager = new InputManager();
            collisionManager = new CollisionManager();
            levelManager = new LevelManager();
        }

        public void Start()
        {
            
            LoadLevel1();

            //levelManager.CurrentLevel = 2;
            //LoadLevel2();
        }
        private void ClearLevel()
        {
            // Clear enemies
            foreach (Enemy enemy in enemies)
                enemy.Destroy();
            enemies.Clear();

            // Clear bullets
            foreach (Bullet bullet in playerBullets)
                bullet.Destroy();
            playerBullets.Clear();

            foreach (Bullet bullet in gunBullets)
                bullet.Destroy();
            gunBullets.Clear();

            // Clear bombs
            foreach (Bomb bomb in bombs)
                bomb.Destroy();
            bombs.Clear();

            // Clear pickups
            foreach (Coin coin in coins)
                coin.Destroy();
            coins.Clear();

            foreach (AmmoCrate ammo in ammoCrates)
                ammo.Destroy();
            ammoCrates.Clear();

            // Clear items
            foreach (Item item in items)
                item.Destroy();
            items.Clear();

            // Clear gun
            if (gun != null)
                gun.Destroy();

            // Clear player
            if (player != null)
                player.Destroy();

            // Clear walls
            walls.Clear();
        }
        private void LoadLevel2()
        {
            ClearLevel();

            // Step 2 - Change background
            form.BackgroundImage = Resources.back2;
            form.BackgroundImageLayout = ImageLayout.Stretch;

            // Step 3 - Reset level manager for level 2
            levelManager.RiddlePassed = false;
            levelManager.KeyPickedUp = false;
            levelManager.LockerOpened = false;
            levelManager.CorrectCount = 0;
            levelManager.SelectRandomRiddles();
            DefineWalls2();
            CreatePlayer();
            CreateGun();
            CreateEnemiesLevel2();
            CreateItemsLevel2();
            CreatePickupsLevel2();
        }

       
        private void LoadLevel1()
        {
            DefineWalls();
            CreatePlayer();
            CreateGun();
            CreateEnemies();
            CreateItems();
            CreatePickups();
            CreateUI();
            gameTimer.Start();
        }
        private void CreateEnemiesLevel2()
        {
            Enemy enemy1 = new Enemy(form,
                200,   // ← X position change karo
                200,   // ← Y position change karo
                Resources.enemy1, 1);
            enemy1.Speed = 7;
            enemies.Add(enemy1);

            Enemy enemy2 = new Enemy(form,
                500,   // ← X position change karo
                150,   // ← Y position change karo
                Resources.enemy2, 2);
            enemy2.Speed = 7;
            enemies.Add(enemy2);

            Enemy enemy3 = new Enemy(form,
                500,   // ← X position change karo
                50,   
                Resources.e3, 1);
            enemy3.Speed = 8;
            enemies.Add(enemy3);
        }
        private void CreateItemsLevel2()
        {
            items.Add(new Item(form,
                110,   // ← X change karo
                300,   // ← Y change karo
                Resources.key, ItemType.Key));

            items.Add(new Item(form,
                450,   // ← X change karo
                200,   // ← Y change karo
                Resources.locker, ItemType.Locker));

            items.Add(new Item(form,
                450,   // ← X change karo
                450,   // ← Y change karo
                Resources.button_panel, ItemType.Button));

            items.Add(new Item(form,
                490,   // ← X change karo
                460,   // ← Y change karo
                Resources.flag, ItemType.Flag));
        }
        private void CreatePickupsLevel2()
        {
            ammoCrates.Add(new AmmoCrate(form, 50, 200, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 100, 270, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 500, 300, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 700, 150, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 290, 490, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 70, 50, Resources.Amo));

            coins.Add(new Coin(form, 200, 170, Resources.coin));
            coins.Add(new Coin(form, 400, 170, Resources.coin));
            coins.Add(new Coin(form, 600, 170, Resources.coin));
            coins.Add(new Coin(form, 800, 170, Resources.coin));
            coins.Add(new Coin(form, 200, 440, Resources.coin));
            coins.Add(new Coin(form, 500, 440, Resources.coin));
        }
        public void Update()
        {
            HandlePlayerMovement();
            HandlePlayerShooting();
            UpdatePlayerBullets();
            UpdateGunBullets();
            UpdateBombs();
            UpdateEnemies();
            UpdateGunShooting();
            UpdateBombSpawning();
            DetectCollisions();
            CheckGameConditions();
            UpdateUI();
        }

        private void DefineWalls()
        {
            walls.Clear();
            walls.Add(new Rectangle(0, 0, 934, 22));
            walls.Add(new Rectangle(0, 530, 934, 22));
            walls.Add(new Rectangle(0, 0, 22, 552));
            walls.Add(new Rectangle(912, 0, 22, 552));
            walls.Add(new Rectangle(107, 30, 80, 24));
            walls.Add(new Rectangle(383, 18, 15, 145));
            walls.Add(new Rectangle(262, 118, 15, 45));
            walls.Add(new Rectangle(196, 110, 10, 235));
            walls.Add(new Rectangle(196, 110, 80, 15));
            walls.Add(new Rectangle(212, 260, 75, 37));
            walls.Add(new Rectangle(22, 143, 57, 13));
            walls.Add(new Rectangle(22, 294, 65, 13));
            walls.Add(new Rectangle(140, 193, 55, 19));
            walls.Add(new Rectangle(835, 99, 72, 17));
            walls.Add(new Rectangle(748, 137, 78, 18));
            walls.Add(new Rectangle(541, 185, 225, 55));
            walls.Add(new Rectangle(415, 303, 318, 35));
            walls.Add(new Rectangle(162, 400, 490, 13));
            walls.Add(new Rectangle(160, 422, 490, 16));
            walls.Add(new Rectangle(715, 467, 74, 59));
            walls.Add(new Rectangle(110, 489, 165, 42));
        }
        private void DefineWalls2()
        {
            walls.Clear();
            // OUTER BORDERS
            walls.Add(new Rectangle(0, 0, 930, 15));        // 0 Top
            walls.Add(new Rectangle(0, 530, 934, 22));      // 1 Bottom
            walls.Add(new Rectangle(0, 0, 30, 552));        // 2 Left
            walls.Add(new Rectangle(902, 0, 25, 552));      // 3 Right

            walls.Add(new Rectangle(158, 63, 170, 18));      // 4 top horizontal
            walls.Add(new Rectangle(88, 130, 18, 210));      // 5 left vertical
            walls.Add(new Rectangle(88, 333, 165, 15));     // 6 bottom horizontal
            walls.Add(new Rectangle(313, 83, 15, 185));     // 7 right vertical

            // LEFT INNER PLATFORMS
            walls.Add(new Rectangle(95, 135, 155, 16));     // 8 middle left
            walls.Add(new Rectangle(158, 255, 155, 18));     // 9 middle left 2

            walls.Add(new Rectangle(590, 130, 80, 15));    // 13 middle horizontal

            // RIGHT BIG SQUARE
            walls.Add(new Rectangle(585, 80, 16, 68));     // 10 left vertical
            walls.Add(new Rectangle(584, 63, 190, 11));     // 11 top horizontal
            walls.Add(new Rectangle(760, 83, 15, 270));     // 12 right vertical
            walls.Add(new Rectangle(630, 252, 130, 15));    // 13 middle horizontal
            walls.Add(new Rectangle(585, 335, 181, 11));    // 14 bottom horizontal


            // MIDDLE SMALL SQUARES
            walls.Add(new Rectangle(372, 196, 62, 55));     // 16 left small square
            walls.Add(new Rectangle(497, 196, 62, 55));     // 17 right small square

            // LONG BARS
            walls.Add(new Rectangle(157, 402, 534, 15));    // 18 long bar 1
            walls.Add(new Rectangle(157, 420, 534, 15));    // 19 long bar 2

            // BOTTOM LEFT TRIANGLES
            walls.Add(new Rectangle(123, 507, 165, 23));     // 20 triangles

            // BOTTOM RIGHT GRID
            walls.Add(new Rectangle(710, 482, 97, 50));     // 21 grid top left
        }


        private void CreatePlayer()
        {
            int startX = form.ClientSize.Width / 2 - 400;
            int startY = form.ClientSize.Height - 47 - 40;
            player = new Player(form, startX, startY, Resources.Player);
            player.BulletCount = 0;
        }

        private void CreateGun()
        {
            int gunX = form.ClientSize.Width - 147;
            int gunY = form.ClientSize.Height - 200;
            gun = new Gun(form, gunX, gunY, Resources.gun1);
            gun.IsActive = true;
        }

        private void CreateEnemies()
        {
            Enemy enemy1 = new Enemy(form,
                form.ClientSize.Width / 2 - 300,
                form.ClientSize.Height - 45 - 453,
                Resources.enemy1, 1);
            enemies.Add(enemy1);

            Enemy enemy2 = new Enemy(form,
                form.ClientSize.Width / 2 + 120,
                form.ClientSize.Height - 45 - 435,
                Resources.enemy2, 2);
            enemies.Add(enemy2);
        }

        private void CreateItems()
        {
            items.Add(new Item(form,
                form.ClientSize.Width / 2 - 420,
                form.ClientSize.Height - 21 - 510,
                Resources.key, ItemType.Key));

            items.Add(new Item(form,
                form.ClientSize.Width / 2 + 400,
                form.ClientSize.Height - 37 - 490,
                Resources.locker, ItemType.Locker));

            items.Add(new Item(form,
                form.ClientSize.Width / 2 - 90,
                form.ClientSize.Height - 37 - 170,
                Resources.button_panel, ItemType.Button));

            items.Add(new Item(form,
                form.ClientSize.Width / 2,
                form.ClientSize.Height - 50 - 40,
                Resources.flag, ItemType.Flag));
        }

        private void CreatePickups()
        {
            ammoCrates.Add(new AmmoCrate(form, 100, 300, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 500, 150, Resources.Amo));
            ammoCrates.Add(new AmmoCrate(form, 700, 400, Resources.Amo));

            coins.Add(new Coin(form, 100, 200, Resources.coin));
            coins.Add(new Coin(form, 300, 150, Resources.coin));
            coins.Add(new Coin(form, 500, 250, Resources.coin));
            coins.Add(new Coin(form, 700, 100, Resources.coin));
            coins.Add(new Coin(form, 100, 390, Resources.coin));
            coins.Add(new Coin(form, 770, 120, Resources.coin));
            coins.Add(new Coin(form, 410, 450, Resources.coin));
        }

        private void CreateUI()
        {
            lblScore = new Label
            {
                Text = "Score: 0",
                ForeColor = System.Drawing.Color.Yellow,
                BackColor = System.Drawing.Color.Transparent,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                Left = 10,
                Top = 5,
                AutoSize = true
            };
            form.Controls.Add(lblScore);

            lblBullets = new Label
            {
                Text = "Bullets: 0",
                ForeColor = System.Drawing.Color.Orange,
                BackColor = System.Drawing.Color.Transparent,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                Left = 200,
                Top = 5,
                AutoSize = true
            };
            form.Controls.Add(lblBullets);

            pbHealth = new ProgressBar
            {
                Minimum = 0,
                Maximum = player.MaxHealth,
                Value = player.Health,
                Width = 150,
                Height = 10,
                Left = 400,
                Top = 5
            };
            form.Controls.Add(pbHealth);
        }

        private void HandlePlayerMovement()
        {
            int newX = player.X;
            int newY = player.Y;

            if (inputManager.MoveLeft()) newX -= player.Speed;
            if (inputManager.MoveRight()) newX += player.Speed;
            if (inputManager.MoveUp()) newY -= player.Speed;
            if (inputManager.MoveDown()) newY += player.Speed;

            Rectangle newBounds = new Rectangle(newX, newY, player.Width, player.Height);
            if (!collisionManager.CheckWallCollision(newBounds, walls))
            {
                player.X = newX;
                player.Y = newY;
            }
        }

        private void HandlePlayerShooting()
        {
            if (shootCooldown > 0) shootCooldown--;

            if (inputManager.Fire() && player.CanShoot() && shootCooldown == 0)
            {
                Bullet bullet = new Bullet(form,
                    player.X + player.Width / 2,
                    player.Y,
                    Resources.redbulet,
                    BulletDirection.Up);
                bullet.Sprite.Size = new Size(15, 20);
                bullet.Sprite.SizeMode = PictureBoxSizeMode.StretchImage;
                playerBullets.Add(bullet);
                player.UseBullet();
                shootCooldown = 15;
            }
        }

        private void UpdatePlayerBullets()
        {
            foreach (Bullet bullet in playerBullets.ToArray())
            {
                bullet.Move();

                foreach (Enemy enemy in enemies)
                {
                    if (enemy.IsAlive && bullet.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        enemy.TakeDamage(1);
                        bullet.Destroy();
                        playerBullets.Remove(bullet);
                        if (!enemy.IsAlive)
                            player.AddScore(10);
                        break;
                    }
                }

                if (bullet.IsOffScreen(form.ClientSize.Width, form.ClientSize.Height))
                {
                    bullet.Destroy();
                    playerBullets.Remove(bullet);
                }
            }
        }

        private void UpdateGunBullets()
        {
            foreach (Bullet bullet in gunBullets.ToArray())
            {
                bullet.Move();

                if (bullet.Bounds.IntersectsWith(player.Bounds))
                {
                    player.TakeDamage(20);
                    bullet.Destroy();
                    gunBullets.Remove(bullet);
                    if (player.Health <= 0)
                    {
                        GameOver();
                        return;
                    }
                    continue;
                }

                if (bullet.X < 0)
                {
                    bullet.Destroy();
                    gunBullets.Remove(bullet);
                }
            }
        }

        private void UpdateGunShooting()
        {
            if (!levelManager.RiddlePassed && gun != null && gun.IsActive)
            {
                fireTimer++;
                if (fireTimer >= 7)
                {
                    fireTimer = 0;
                    Bullet bullet = new Bullet(form,
                        gun.X - 20,
                        gun.Y + 10,
                        Resources.bullet,
                        BulletDirection.Left);
                    gunBullets.Add(bullet);
                    bullet.BringToFront();
                }
            }
        }

        private void UpdateBombSpawning()
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsAlive && enemy.Type == 2)
                {
                    bombSpawnTimer++;
                    if (bombSpawnTimer >= 20)
                    {
                        bombSpawnTimer = 0;
                        Bomb bomb = new Bomb(form,
                            enemy.X + enemy.Width / 2,
                            enemy.Y + enemy.Height,
                            Resources.bomb);
                        bombs.Add(bomb);
                    }
                    break;
                }
            }
        }

        private void UpdateBombs()
        {
            foreach (Bomb bomb in bombs.ToArray())
            {
                bomb.Move();

                if (bomb.Bounds.IntersectsWith(player.Bounds))
                {
                    player.TakeDamage(25);
                    bomb.Destroy();
                    bombs.Remove(bomb);
                    if (player.Health <= 0)
                    {
                        GameOver();
                        return;
                    }
                    continue;
                }

                bool hitWall = false;
                foreach (Rectangle wall in walls)
                {
                    if (bomb.Bounds.IntersectsWith(wall))
                    {
                        hitWall = true;
                        break;
                    }
                }

                if (hitWall || bomb.Y > form.ClientSize.Height)
                {
                    bomb.Destroy();
                    bombs.Remove(bomb);
                }
            }
        }

        private void UpdateEnemies()
        {
            foreach (Enemy enemy in enemies)
            {
                if (!enemy.IsAlive) continue;
                enemy.Move();
                if (collisionManager.CheckWallCollision(enemy.Bounds, walls))
                {
                    enemy.ToggleDirection();
                    enemy.Move();
                }
            }
        }

        private void DetectCollisions()
        {
            if (enemyDamageCooldown > 0) enemyDamageCooldown--;

            collisionManager.CheckPlayerEnemyCollision(player, enemies, ref enemyDamageCooldown, OnGameOver);
            collisionManager.CheckBulletEnemyCollision(playerBullets, enemies, player);
            collisionManager.CheckBulletPlayerCollision(gunBullets, player, OnGameOver);
            collisionManager.CheckBombPlayerCollision(bombs, player, OnGameOver);
            collisionManager.CheckAmmoPickup(ammoCrates, player);
            collisionManager.CheckCoinPickup(coins, player);
            collisionManager.CheckItemCollision(items, player, levelManager, ShowRiddleForm, GameWin);
        }

        private void CheckGameConditions()
        {
            form.Text = $"Score: {player.Score}";
        }

        private void UpdateUI()
        {
            lblScore.Text = $"Score: {player.Score}";
            lblBullets.Text = $"Bullets: {player.BulletCount}";
            pbHealth.Value = player.Health;

            foreach (Enemy enemy in enemies)
                enemy.UpdateHealthBar();
        }

        private void ShowRiddleForm()
        {
            gameTimer.Stop();

            UI.RiddleForm riddleForm = new UI.RiddleForm(levelManager);
            riddleForm.StartPosition = FormStartPosition.CenterParent;
            riddleForm.ShowDialog();

            if (levelManager.RiddlePassed)
            {
                if (gun != null)
                {
                    gun.IsActive = false;
                    gun.Sprite.Visible = false;
                }

                foreach (Item item in items)
                {
                    if (item.Type == ItemType.Button)
                    {
                        item.Reveal();
                        break;
                    }
                }

                levelManager.LockerOpened = true;
            }

            gameTimer.Start();
        }

        private void OnGameOver()
        {
            GameOver();
        }

        private void GameOver()
        {
            gameTimer.Stop();
            MessageBox.Show("GAME OVER!", "Game Over");
            form.Close();
        }

        private void GameWin()
        {
            if (levelManager.CurrentLevel == 1)
            {
                // Level 1 complete, load level 2
                levelManager.CurrentLevel = 2;
                LoadLevel2();
            }
            else
            {
                // Level 2 complete, actual game win
                gameTimer.Stop();
                MessageBox.Show("YOU WIN! Game Complete!", "Congratulations!");
                form.Close();
            }
        }
    }
}