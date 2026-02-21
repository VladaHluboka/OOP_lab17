using OOP_lab17;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_lab17
{
    internal abstract class Pair
    {
        private double _a;
        private double _b;
        public double First
        {
            get { return _a; }
            set { _a = value; }

        }
        public double Second
        {
            get { return _b; }
            set { _b = value; }
        }
        public abstract Pair Add(Pair other);
        public abstract Pair Subtract(Pair other);
        public abstract Pair Multiply(Pair other);
        public abstract Pair Divide(Pair other);

    }
    internal class Fazzynumber : Pair
    {
        public override Pair Add(Pair other)
        {
            Fazzynumber result = new Fazzynumber();
            result.First = this.First + other.First;
            result.Second = this.Second + other.Second;
            return result;
        }
        public override Pair Subtract(Pair other)
        {
            Fazzynumber result = new Fazzynumber();
            result.First = this.First - other.Second;
            result.Second = this.Second - other.First;
            return result;
        }
        public override Pair Multiply(Pair other)
        {
            Fazzynumber result = new Fazzynumber();
            if (other.First > 0)
            {
                result.First = this.First * other.First;
                result.Second = this.Second * other.Second;
            }
            return result;
        }
        public override Pair Divide(Pair other)
        {
            Fazzynumber result = new Fazzynumber();
            if (other.First > 0)
            {
                result.First = this.First / other.Second;
                result.Second = this.Second / other.First;
            }
            return result;
        }
    }
    internal class Complex : Pair
    {
        public override Pair Add(Pair other)
        {
            Complex result = new Complex();
            result.First = this.First + other.First;
            result.Second = this.Second + other.Second;
            return result;
        }
        public override Pair Subtract(Pair other)
        {
            Complex result = new Complex();
            result.First = this.First - other.First;
            result.Second = this.Second - other.Second;
            return result;
        }
        public override Pair Multiply(Pair other)
        {
            Complex result = new Complex();
            result.First = (this.First * other.First) - (this.Second * other.Second);
            result.Second = (this.First * other.Second) + (this.Second * other.First);

            return result;
        }
        public override Pair Divide(Pair other)
        {
            Complex result = new Complex();
            double den = other.First * other.First + other.Second * other.Second;
            if (den != 0)
            {
                result.First = (this.First * other.First + this.Second * other.Second) / den;
                result.Second = (this.Second * other.First - this.First * other.Second) / den;
            }
            return result;
        }
    }
}
