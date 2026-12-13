using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Ksnm.Numerics;

/// <summary>
/// 128ビット固定小数点数
/// 111～111.1111～111
/// <--16-->.<--112-->
/// </summary>
public readonly struct Fixed128Q112 :
    IComparisonOperators<Fixed128Q112, Fixed128Q112, bool>,
    IAdditionOperators<Fixed128Q112, Fixed128Q112, Fixed128Q112>,
    ISubtractionOperators<Fixed128Q112, Fixed128Q112, Fixed128Q112>,
    IBitwiseOperators<Fixed128Q112, Int128, Fixed128Q112>,
    IShiftOperators<Fixed128Q112, int, Fixed128Q112>
{
    /// <summary>
    /// 小数部のビット数(128 - 16)
    /// </summary>
    public const int FractionLength = 112;
    public static readonly Int128 FractionMask = (Int128.One << FractionLength) - 1;
    public static readonly Fixed128Q112 Two = new(2, 0);
    public static readonly Fixed128Q112 One = new(1, 0);
    public static readonly Fixed128Q112 Zero = new();
    public Int128 Bits { get; }
    /// <summary>
    /// 整数部
    /// </summary>
    public Int128 Integer => Bits >> FractionLength;
    /// <summary>
    /// 小数部
    /// </summary>
    public Int128 Fraction => Bits & FractionMask;

    public string BinaryString => Bits.ToString("B128");

    public string HexadecimalString => Bits.ToString("X32");

    #region コンストラクタ
    /// <summary>
    /// 0で初期化
    /// </summary>
    public Fixed128Q112()
    {
        Bits = Int128.Zero;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public Fixed128Q112(Int128 bits)
    {
        Bits = bits;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public Fixed128Q112(UInt128 bits)
    {
        Bits = (Int128)bits;
    }
    /// <summary>
    /// 整数部と小数部を個別に指定
    /// </summary>
    /// <param name="integer">整数部</param>
    /// <param name="fraction">小数部</param>
    public Fixed128Q112(Int128 integer, Int128 fraction)
    {
        Bits = integer << FractionLength;
        Bits |= fraction;
    }
    #endregion コンストラクタ

    #region 型変換
    public static implicit operator Fixed128Q112(UInt16 value)
    {
        return new Fixed128Q112(value, Int128.Zero);
    }
    public static explicit operator Fixed128Q112(Int128 value)
    {
        return new Fixed128Q112(value, Int128.Zero);
    }
    public static explicit operator Fixed128Q112(Double value)
    {
        return new Fixed128Q112((Int128)(value * (double)One.Bits));
    }
    public static explicit operator double(Fixed128Q112 value)
    {
        return (double)value.Bits / (double)One.Bits;
    }
    public static explicit operator Fixed128Q112(Fixed128Q115 value)
    {
        var roundedBits = RoundRightShift(value.Bits, 3);
        return new Fixed128Q112(roundedBits);
    }
    #endregion 型変換

    #region IComparisonOperators
    public static bool operator >(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits > right.Bits;
    }

    public static bool operator >=(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits >= right.Bits;
    }

    public static bool operator <(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits < right.Bits;
    }

    public static bool operator <=(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits <= right.Bits;
    }

    public static bool operator ==(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits == right.Bits;
    }

    public static bool operator !=(Fixed128Q112 left, Fixed128Q112 right)
    {
        return left.Bits != right.Bits;
    }
    #endregion IComparisonOperators

    #region IAdditionOperators
    public static Fixed128Q112 operator +(Fixed128Q112 left, Fixed128Q112 right)
    {
        return new(left.Bits + right.Bits);
    }
    #endregion IAdditionOperators

    #region ISubtractionOperators
    public static Fixed128Q112 operator -(Fixed128Q112 left, Fixed128Q112 right)
    {
        return new(left.Bits - right.Bits);
    }
    #endregion ISubtractionOperators

    #region IBitwiseOperators
    public static Fixed128Q112 operator &(Fixed128Q112 left, Int128 right)
    {
        return new(left.Bits & right);
    }

    public static Fixed128Q112 operator |(Fixed128Q112 left, Int128 right)
    {
        return new(left.Bits | right);
    }

    public static Fixed128Q112 operator ^(Fixed128Q112 left, Int128 right)
    {
        return new(left.Bits ^ right);
    }

    public static Fixed128Q112 operator ~(Fixed128Q112 value)
    {
        return new(~value.Bits);
    }
    #endregion IBitwiseOperators

    #region IShiftOperators
    public static Fixed128Q112 operator <<(Fixed128Q112 value, int shiftAmount)
    {
        return new(value.Bits << shiftAmount);
    }

    public static Fixed128Q112 operator >>(Fixed128Q112 value, int shiftAmount)
    {
        return new(value.Bits >> shiftAmount);
    }

    public static Fixed128Q112 operator >>>(Fixed128Q112 value, int shiftAmount)
    {
        return new(value.Bits >>> shiftAmount);
    }
    #endregion IShiftOperators

    #region
    public override string ToString()
    {
        return ((double)this).ToString();
    }
    public override bool Equals(object? obj)
    {
        return obj is Fixed128Q112 other && Bits == other.Bits;
    }

    public override int GetHashCode()
    {
        return Bits.GetHashCode();
    }
    #endregion

    /// <summary>
    /// value を shift ビット右に丸めてシフトします。
    /// * 境界値では、最後のbitが偶数になるように丸めます。
    /// </summary>
    private static UInt128 RoundRightShift(UInt128 value, int shift)
    {
        if (shift <= 0)
            return value << (-shift);

        if (shift >= 128)
            return 0;

        UInt128 result = value >> shift;

        UInt128 mask = (UInt128.One << shift) - 1;

        UInt128 remainder = value & mask;

        UInt128 half = UInt128.One << (shift - 1);

        if (remainder > half || (remainder == half && (result & 1) != 0))
        {
            result++;
        }

        return result;
    }
    private static Int128 RoundRightShift(Int128 value, int shift)
    {
        return (Int128)RoundRightShift((UInt128)value, shift);
    }
}
