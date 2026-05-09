using System;
using System.Collections.Generic;
using System.Text;

namespace Circles
{
    public class Circle
    {
        public event Action<Circle> OnDead;
        private int speed = 200;
        int r;
        Vector2D dir, pos;
        Color color;
        Color[] pastelColors = new Color[]
        {
            Color.FromArgb(255, 179, 186),   // Пастельно-розовый
            Color.FromArgb(255, 223, 186),   // Пастельно-персиковый
            Color.FromArgb(255, 255, 186),   // Пастельно-желтый
            Color.FromArgb(186, 255, 186),   // Пастельно-зеленый
            Color.FromArgb(186, 255, 255),   // Пастельно-голубой
            Color.FromArgb(186, 186, 255),   // Пастельно-синий
            Color.FromArgb(223, 186, 255),   // Пастельно-фиолетовый
            Color.FromArgb(255, 186, 223),   // Пастельно-лавандовый
            Color.FromArgb(255, 204, 229),   // Пастельно-розовый (светлый)
            Color.FromArgb(204, 255, 204),   // Пастельно-мятный
            Color.FromArgb(204, 229, 255),   // Пастельно-небесный
            Color.FromArgb(255, 229, 204),   // Пастельно-абрикосовый
            Color.FromArgb(229, 204, 255),   // Пастельно-сиреневый
            Color.FromArgb(255, 217, 179),   // Пастельно-оранжевый
            Color.FromArgb(217, 255, 179),   // Пастельно-лаймовый
            Color.FromArgb(179, 255, 217),   // Пастельно-аквамариновый
            Color.FromArgb(179, 217, 255),   // Пастельно-васильковый
            Color.FromArgb(255, 179, 217),   // Пастельно-малиновый
            Color.FromArgb(230, 230, 250),   // Пастельно-лиловый
            Color.FromArgb(255, 228, 225)    // Пастельно-коралловый
        };
        private static readonly Random random = new Random();

        public Circle()
        {
            r = 10;
            dir = new Vector2D(random.NextDouble(), random.NextDouble());
            pos = new Vector2D(0,0);
            color = pastelColors[random.Next(pastelColors.Length)];
        }

        public Circle(int radius, Vector2D position, Vector2D direction = null)
        {
            if (radius > 0 && position != null)
            {
                if (direction == null)
                {
                    dir = new Vector2D(random.NextDouble(), random.NextDouble());
                }
                else dir = direction;
                color = pastelColors[random.Next(pastelColors.Length)];
                pos = position;
            }
            else
            {
                throw new ArgumentException("xexe");
            }
        }
        public Circle(Vector2D position, Vector2D direction = null)
        {
            r = 10;
            if (position != null)
            {
                if (direction == null)
                {
                    dir = new Vector2D(random.NextDouble(), random.NextDouble());
                }
                else dir = direction;
                color = pastelColors[random.Next(pastelColors.Length)];
                pos = position;
            }
            else
            {
                throw new ArgumentException("xexe");
            }
        }
        public void Draw(Graphics g)
        {
            g.FillEllipse(new SolidBrush(color), new Rectangle((int)pos.X - r,(int)pos.Y - r,r*2,r*2));
        }
        public void Move(Rectangle border, float deltaTime)
        {
            pos += dir.Normalized * speed * deltaTime;
            if (pos.X - r < border.Left)
            {
                pos.X = border.Left + r;
                dir.X = -dir.X;
            }
            else if (pos.X + r > border.Right)
            {
                pos.X = border.Right - r;
                dir.X = -dir.X;
            }

            if (pos.Y - r < border.Top)
            {
                pos.Y = border.Top + r;
                dir.Y = -dir.Y;
            }
            else if (pos.Y + r > border.Bottom)
            {
                pos.Y = border.Bottom - r;
                dir.Y = -dir.Y;
            }
            if (pos.X > border.Right || pos.X < border.Left ||
                pos.Y > border.Bottom || pos.Y < border.Top)
            {
                Die();
            }
        }
        private void Die()
        {
            OnDead?.Invoke(this);
        }
        public static void CollisionCheck(Circle one, Circle two)
        {
            double dx = one.pos.X - two.pos.X;
            double dy = one.pos.Y - two.pos.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            double minDistance = one.r + two.r;

            if (distance >= minDistance) return;

            double overlap = minDistance - distance;
            double angle = Math.Atan2(dy, dx);

            double shiftX = Math.Cos(angle) * (overlap / 2);
            double shiftY = Math.Sin(angle) * (overlap / 2);

            one.pos = new Vector2D(one.pos.X + shiftX, one.pos.Y + shiftY);
            two.pos = new Vector2D(two.pos.X - shiftX, two.pos.Y - shiftY);

            // 2. МЕНЯЕМ НАПРАВЛЕНИЕ (отскок)
            // Вектор от одного круга к другому (нормаль)
            Vector2D normal = new Vector2D(dx, dy).Normalize();

            // Отражаем направления относительно нормали
            // Формула отражения: R = V - 2 * (V · N) * N
            Vector2D newDir1 = one.dir - normal * (2 * one.dir.Dot(normal));
            Vector2D newDir2 = two.dir - normal * (2 * two.dir.Dot(normal));

            one.dir = newDir1.Normalize();
            two.dir = newDir2.Normalize();
        }

    }
}
