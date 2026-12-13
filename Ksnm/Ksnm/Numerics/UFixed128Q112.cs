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
public readonly struct UFixed128Q112 :
    IComparisonOperators<UFixed128Q112, UFixed128Q112, bool>,
    IAdditionOperators<UFixed128Q112, UFixed128Q112, UFixed128Q112>,
    ISubtractionOperators<UFixed128Q112, UFixed128Q112, UFixed128Q112>,
    IBitwiseOperators<UFixed128Q112, UInt128, UFixed128Q112>,
    IShiftOperators<UFixed128Q112, int, UFixed128Q112>
{
    /// <summary>
    /// 小数部のビット数(128 - 16)
    /// </summary>
    public const int FractionLength = 112;
    public static readonly UInt128 FractionMask = (UInt128.One << FractionLength) - 1;
    public static readonly UFixed128Q112 Two = new(2, UInt128.Zero);
    public static readonly UFixed128Q112 One = new(1, UInt128.Zero);
    public static readonly UFixed128Q112 Zero = new();
    public UInt128 Bits { get; }
    /// <summary>
    /// 整数部
    /// </summary>
    public UInt128 Integer => Bits >> FractionLength;
    /// <summary>
    /// 小数部
    /// </summary>
    public UInt128 Fraction => Bits & FractionMask;

    #region コンストラクタ
    /// <summary>
    /// 0で初期化
    /// </summary>
    public UFixed128Q112()
    {
        Bits = UInt128.Zero;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public UFixed128Q112(UInt128 bits)
    {
        Bits = bits;
    }
    /// <summary>
    /// 整数部と小数部を個別に指定
    /// </summary>
    /// <param name="integer">整数部</param>
    /// <param name="fraction">小数部</param>
    public UFixed128Q112(UInt128 integer, UInt128 fraction)
    {
        Bits = integer << FractionLength;
        Bits |= fraction;
    }
    #endregion コンストラクタ

    #region 型変換
    public static implicit operator UFixed128Q112(UInt16 value)
    {
        return new UFixed128Q112(value, UInt128.Zero);
    }
    public static explicit operator UFixed128Q112(UInt128 value)
    {
        return new UFixed128Q112(value, UInt128.Zero);
    }
    public static explicit operator double(UFixed128Q112 value)
    {
        return (double)value.Bits / (double)One.Bits;
    }
    public static explicit operator UFixed128Q112(double value)
    {
        return new UFixed128Q112((UInt128)(value * (double)One.Bits));
    }
    public static explicit operator UFixed128Q112(UFixed128Q115 value)
    {
        var roundedBits = RoundRightShift(value.Bits, 3);
        return new UFixed128Q112(roundedBits);
    }
    #endregion 型変換

    #region IComparisonOperators
    public static bool operator >(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits > right.Bits;
    }

    public static bool operator >=(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits >= right.Bits;
    }

    public static bool operator <(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits < right.Bits;
    }

    public static bool operator <=(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits <= right.Bits;
    }

    public static bool operator ==(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits == right.Bits;
    }

    public static bool operator !=(UFixed128Q112 left, UFixed128Q112 right)
    {
        return left.Bits != right.Bits;
    }
    #endregion IComparisonOperators

    #region IAdditionOperators
    public static UFixed128Q112 operator +(UFixed128Q112 left, UFixed128Q112 right)
    {
        return new(left.Bits + right.Bits);
    }
    #endregion IAdditionOperators

    #region ISubtractionOperators
    public static UFixed128Q112 operator -(UFixed128Q112 left, UFixed128Q112 right)
    {
        return new(left.Bits - right.Bits);
    }
    #endregion ISubtractionOperators

    #region IBitwiseOperators
    public static UFixed128Q112 operator &(UFixed128Q112 left, UInt128 right)
    {
        return new(left.Bits & right);
    }

    public static UFixed128Q112 operator |(UFixed128Q112 left, UInt128 right)
    {
        return new(left.Bits | right);
    }

    public static UFixed128Q112 operator ^(UFixed128Q112 left, UInt128 right)
    {
        return new(left.Bits ^ right);
    }

    public static UFixed128Q112 operator ~(UFixed128Q112 value)
    {
        return new(~value.Bits);
    }
    #endregion IBitwiseOperators

    #region IShiftOperators
    public static UFixed128Q112 operator <<(UFixed128Q112 value, int shiftAmount)
    {
        return new(value.Bits << shiftAmount);
    }

    public static UFixed128Q112 operator >>(UFixed128Q112 value, int shiftAmount)
    {
        return new(value.Bits >> shiftAmount);
    }

    public static UFixed128Q112 operator >>>(UFixed128Q112 value, int shiftAmount)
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
        return obj is UFixed128Q112 other && Bits == other.Bits;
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
