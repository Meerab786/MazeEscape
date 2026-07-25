using MazeEscape.Enums; 
using MazeEscape.GameObjects;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MazeEscape.Interfaces;

namespace MazeEscape.Managers
{

    // CollisionManager uses the ICollidable interface (same pattern as Space Shooter)
    // It does NOT know the internal details of Player/Enemy/Bullet - it just
    // calls OnCollision() and lets each object decide what happens to itself.
    // This is the Interface Segregation + Polymorphism OOP principles in action.
    public class CollisionManager
    {
        // Generic two-object collision check - uses ICollidable (from Space Shooter pattern)
        public void CheckCollision(GameObject a, GameObject b)
        {
            if (!a.IsAlive || !b.IsAlive) return;
            if (!a.Bounds.IntersectsWith(b.Bounds)) return;

            if (a is ICollidable ca) ca.OnCollision(b);
            if (b is ICollidable cb) cb.OnCollision(a);
        }

        // Wall collision - returns true if rect overlaps any wall
        public bool CheckWallCollision(Rectangle rect, List<Rectangle> walls)
        {
            foreach (Rectangle wall in walls)
            {
                if (rect.IntersectsWith(wall)) return true;
            }
            return false;
        }

        public void CheckPlayerEnemyCollision(Player player, List<Enemy> enemies,ref int damageCooldown, Action onGameOver)
        {
            if (damageCooldown > 0) { damageCooldown--; return; }
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsAlive && player.Bounds.IntersectsWith(enemy.Bounds))
                {
                    // Delegate to ICollidable - Player decides its own reaction
                    ((ICollidable)player).OnCollision(enemy);
                    damageCooldown = 60;
                    if (player.Health <= 0) onGameOver();
                    break;
                }
            }
        }

        public void CheckBulletEnemyCollision(List<Bullet> bullets,List<Enemy> enemies, Player player)
        {
            foreach (Bullet bullet in bullets.ToArray())
            {
                foreach (Enemy enemy in enemies)
                {
                    if (bullet.IsAlive && enemy.IsAlive && bullet.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        // Both react via ICollidable
                        CheckCollision(bullet, enemy);
                        bullets.Remove(bullet);
                        if (!enemy.IsAlive)
                            player.AddScore(10);
                        break;
                    }
                }
            }
        }

        public void CheckBulletPlayerCollision(List<Bullet> bullets,Player player, Action onGameOver)
        {
            foreach (Bullet bullet in bullets.ToArray())
            {
                if (bullet.IsAlive && bullet.Bounds.IntersectsWith(player.Bounds))
                {
                    CheckCollision(bullet, player);
                    bullets.Remove(bullet);
                    if (player.Health <= 0) onGameOver();
                }
            }
        }

        public void CheckBombPlayerCollision(List<Bomb> bombs,Player player, Action onGameOver)
        {
            foreach (Bomb bomb in bombs.ToArray())
            {
                if (bomb.IsAlive && bomb.Bounds.IntersectsWith(player.Bounds))
                {
                    player.TakeDamage(bomb.Damage);
                    bomb.Destroy();
                    bombs.Remove(bomb);
                    if (player.Health <= 0) onGameOver();
                }
            }
        }

        public void CheckAmmoPickup(List<AmmoCrate> ammoCrates, Player player)
        {
            foreach (AmmoCrate ammo in ammoCrates.ToArray())
            {
                if (ammo.IsAlive && player.Bounds.IntersectsWith(ammo.Bounds))
                {
                    player.AddBullets(ammo.BulletAmount);
                    ammo.Destroy();
                    ammoCrates.Remove(ammo);
                }
            }
        }

        public void CheckCoinPickup(List<Coin> coins, Player player)
        {
            foreach (Coin coin in coins.ToArray())
            {
                if (coin.IsAlive && player.Bounds.IntersectsWith(coin.Bounds))
                {
                    player.AddScore(coin.Value);
                    coin.Destroy();
                    coins.Remove(coin);
                }
            }
        }

        public void CheckItemCollision(List<Item> items, Player player,
            LevelManager levelManager, Action showRiddle, Action gameWin)
        {
            foreach (Item item in items.ToArray())
            {
                if (item.IsCollected) continue;
                if (!player.Bounds.IntersectsWith(item.Bounds)) continue;
                switch (item.Type)
                {
                    case ItemType.Key:
                        levelManager.KeyPickedUp = true;
                        item.Collect();
                        break;
                    case ItemType.Locker:
                        if (levelManager.KeyPickedUp && !levelManager.LockerOpened)
                        {
                            showRiddle();
                            item.Collect();
                        }
                        break;
                    case ItemType.Button:
                        if (levelManager.RiddlePassed)
                        {
                            foreach (Item flag in items)
                                if (flag.Type == ItemType.Flag) { flag.Reveal(); break; }
                            item.Collect();
                        }
                        break;

                    case ItemType.Flag:
                        if (item.Sprite.Visible)
                            gameWin();
                        break;
                }
            }
        }
    }
}