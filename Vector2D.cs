using System;
using System.Collections.Generic;
using System.Text;

namespace Circles
{
    public class Vector2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector2D()
        {
            X = 0;
            Y = 0;
        }

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public Vector2D(Vector2D other)
        {
            X = other.X;
            Y = other.Y;
        }

        // Свойства
        public double Length => Math.Sqrt(X * X + Y * Y);
        public double LengthSquared => X * X + Y * Y;
        public Vector2D Normalized => Normalize();
        public double Angle => Math.Atan2(Y, X);

        // Статические методы
        public static Vector2D Zero => new Vector2D(0, 0);
        public static Vector2D One => new Vector2D(1, 1);
        public static Vector2D UnitX => new Vector2D(1, 0);
        public static Vector2D UnitY => new Vector2D(0, 1);

        // Основные методы
        public Vector2D Add(Vector2D other)
        {
            return new Vector2D(X + other.X, Y + other.Y);
        }

        public Vector2D Subtract(Vector2D other)
        {
            return new Vector2D(X - other.X, Y - other.Y);
        }

        public Vector2D Multiply(double scalar)
        {
            return new Vector2D(X * scalar, Y * scalar);
        }

        public Vector2D Divide(double scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Cannot divide by zero");
            return new Vector2D(X / scalar, Y / scalar);
        }

        public double Dot(Vector2D other)
        {
            return X * other.X + Y * other.Y;
        }

        public double Cross(Vector2D other)
        {
            return X * other.Y - Y * other.X;
        }

        public Vector2D Normalize()
        {
            double length = Length;
            if (length == 0)
                return new Vector2D(0, 0);
            return new Vector2D(X / length, Y / length);
        }

        public double DistanceTo(Vector2D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public double DistanceSquaredTo(Vector2D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return dx * dx + dy * dy;
        }

        public Vector2D Rotate(double angleRadians)
        {
            double cos = Math.Cos(angleRadians);
            double sin = Math.Sin(angleRadians);
            return new Vector2D(
                X * cos - Y * sin,
                X * sin + Y * cos
            );
        }

        public Vector2D Rotate90()
        {
            return new Vector2D(-Y, X);
        }

        public Vector2D RotateMinus90()
        {
            return new Vector2D(Y, -X);
        }

        public Vector2D Reflect(Vector2D normal)
        {
            Vector2D n = normal.Normalized;
            double dot = this.Dot(n);
            return new Vector2D(
                X - 2 * dot * n.X,
                Y - 2 * dot * n.Y
            );
        }

        public Vector2D Lerp(Vector2D other, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return new Vector2D(
                X + (other.X - X) * t,
                Y + (other.Y - Y) * t
            );
        }

        public override string ToString()
        {
            return $"({X:F3}, {Y:F3})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Vector2D other)
                return Math.Abs(X - other.X) < 1e-10 && Math.Abs(Y - other.Y) < 1e-10;
            return false;
        }

        public override int GetHashCode()
        {
            unchecked // Разрешаем переполнение
            {
                int hash = 17;
                hash = hash * 23 + X.GetHashCode();
                hash = hash * 23 + Y.GetHashCode();
                return hash;
            }
        }

        // Перегрузка операторов
        public static Vector2D operator +(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X + b.X, a.Y + b.Y);
        }

        public static Vector2D operator -(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X - b.X, a.Y - b.Y);
        }

        public static Vector2D operator -(Vector2D a)
        {
            return new Vector2D(-a.X, -a.Y);
        }

        public static Vector2D operator *(Vector2D a, double scalar)
        {
            return new Vector2D(a.X * scalar, a.Y * scalar);
        }

        public static Vector2D operator *(double scalar, Vector2D a)
        {
            return new Vector2D(a.X * scalar, a.Y * scalar);
        }

        public static Vector2D operator /(Vector2D a, double scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Cannot divide by zero");
            return new Vector2D(a.X / scalar, a.Y / scalar);
        }

        public static bool operator ==(Vector2D a, Vector2D b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return Math.Abs(a.X - b.X) < 1e-10 && Math.Abs(a.Y - b.Y) < 1e-10;
        }

        public static bool operator !=(Vector2D a, Vector2D b)
        {
            return !(a == b);
        }

        // Явное и неявное преобразование
        public static implicit operator System.Drawing.Point(Vector2D v)
        {
            return new System.Drawing.Point((int)v.X, (int)v.Y);
        }

        public static implicit operator System.Drawing.PointF(Vector2D v)
        {
            return new System.Drawing.PointF((float)v.X, (float)v.Y);
        }

        public static implicit operator Vector2D(System.Drawing.Point p)
        {
            return new Vector2D(p.X, p.Y);
        }

        public static implicit operator Vector2D(System.Drawing.PointF p)
        {
            return new Vector2D(p.X, p.Y);
        }
    }
}
