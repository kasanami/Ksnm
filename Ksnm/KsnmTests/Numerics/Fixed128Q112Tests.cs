using Ksnm.Units;
using Newtonsoft.Json.Linq;
using System.Numerics;
using Float64 = System.Double;

namespace Ksnm.Numerics.Tests;

[TestClass()]
public class Fixed128Q112Tests
{
    [TestMethod()]
    public void Test()
    {
        // 0
        {
            var fixed128 = new Fixed128Q112(Int128.Zero);
            Assert.AreEqual(Int128.Zero, fixed128.Bits);
            Assert.AreEqual(Int128.Zero, fixed128.Integer);
            Assert.AreEqual(Int128.Zero, fixed128.Fraction);
        }
        // 1
        {
            var fixed128 = new Fixed128Q112(Int128.One);
            Assert.AreEqual(Int128.One, fixed128.Bits);
            Assert.AreEqual(Int128.Zero, fixed128.Integer);
            Assert.AreEqual(Int128.One, fixed128.Fraction);
        }
        {
            var fixed128 = (Fixed128Q112)1;
            Assert.AreEqual(Int128.One << Fixed128Q112.FractionLength, fixed128.Bits);
            Assert.AreEqual(Int128.One, fixed128.Integer);
            Assert.AreEqual(Int128.Zero, fixed128.Fraction);
        }
        {
            var fixed128 = (Fixed128Q112)1.0;
            Assert.AreEqual(Int128.One << Fixed128Q112.FractionLength, fixed128.Bits);
            Assert.AreEqual(Int128.One, fixed128.Integer);
            Assert.AreEqual(Int128.Zero, fixed128.Fraction);
        }
        {
            var fixed128 = (Fixed128Q112)1.5;
            //Assert.AreEqual(Int128.One << Fixed128Q112.FractionLength, fixed128.Bits);
            Assert.AreEqual(Int128.One, fixed128.Integer);
            Assert.AreEqual(Int128.One << (Fixed128Q112.FractionLength - 1), fixed128.Fraction);
        }
        {
            var fixed128 = (Fixed128Q112)0.5;
            Assert.AreEqual(Int128.One << (Fixed128Q112.FractionLength - 1), fixed128.Bits);
            Assert.AreEqual(Int128.Zero, fixed128.Integer);
            Assert.AreEqual(Int128.One << (Fixed128Q112.FractionLength - 1), fixed128.Fraction);
        }
        {
            var fixed128 = (Fixed128Q112)2.0;
            Assert.AreEqual(Int128.One << (Fixed128Q112.FractionLength + 1), fixed128.Bits);
            Assert.AreEqual(Int128.One << 1, fixed128.Integer);
            Assert.AreEqual(Int128.Zero, fixed128.Fraction);
        }
    }
}