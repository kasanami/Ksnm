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
/// <--13-->.<--115-->
/// </summary>
public readonly struct Fixed128Q115 :
    IComparisonOperators<Fixed128Q115, Fixed128Q115, bool>,
    IAdditionOperators<Fixed128Q115, Fixed128Q115, Fixed128Q115>,
    ISubtractionOperators<Fixed128Q115, Fixed128Q115, Fixed128Q115>,
    IBitwiseOperators<Fixed128Q115, Int128, Fixed128Q115>,
    IShiftOperators<Fixed128Q115, int, Fixed128Q115>
{
    /// <summary>
    /// 小数部のビット数(128 - 13)
    /// </summary>
    public const int FractionLength = 115;
    public static readonly Int128 FractionMask = (Int128.One << FractionLength) - 1;
    public static readonly Fixed128Q115 Two = new(2, 0);
    public static readonly Fixed128Q115 One = new(1, 0);
    public static readonly Fixed128Q115 Zero = new();
    public Int128 Bits { get; }
    /// <summary>
    /// 整数部
    /// </summary>
    public Int128 Integer => Bits >> FractionLength;
    /// <summary>
    /// 小数部
    /// </summary>
    public Int128 Fraction => Bits & FractionMask;

    #region コンストラクタ
    /// <summary>
    /// 0で初期化
    /// </summary>
    public Fixed128Q115()
    {
        Bits = Int128.Zero;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public Fixed128Q115(Int128 bits)
    {
        Bits = bits;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public Fixed128Q115(UInt128 bits)
    {
        Bits = (Int128)bits;
    }
    /// <summary>
    /// 整数部と小数部を個別に指定
    /// </summary>
    /// <param name="integer">整数部</param>
    /// <param name="fraction">小数部</param>
    public Fixed128Q115(Int128 integer, Int128 fraction)
    {
        Bits = integer << FractionLength;
        Bits |= fraction;
    }
    #endregion コンストラクタ

    #region 型変換
    public static implicit operator Fixed128Q115(Int16 value)
    {
        return new Fixed128Q115(value, Int128.Zero);
    }
    public static explicit operator Fixed128Q115(Int128 value)
    {
        return new Fixed128Q115(value, Int128.Zero);
    }
    public static explicit operator double(Fixed128Q115 value)
    {
        return (double)value.Bits / (double)One.Bits;
    }
    public static explicit operator Fixed128Q115(Fixed128Q112 value)
    {
        return new Fixed128Q115(value.Bits << 3);
    }
    public static explicit operator Fixed128Q115(UFixed128Q112 value)
    {
        return new Fixed128Q115(value.Bits << 3);
    }
    #endregion 型変換

    #region IComparisonOperators
    public static bool operator >(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits > right.Bits;
    }

    public static bool operator >=(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits >= right.Bits;
    }

    public static bool operator <(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits < right.Bits;
    }

    public static bool operator <=(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits <= right.Bits;
    }

    public static bool operator ==(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits == right.Bits;
    }

    public static bool operator !=(Fixed128Q115 left, Fixed128Q115 right)
    {
        return left.Bits != right.Bits;
    }
    #endregion IComparisonOperators

    #region IAdditionOperators
    public static Fixed128Q115 operator +(Fixed128Q115 left, Fixed128Q115 right)
    {
        return new(left.Bits + right.Bits);
    }
    #endregion IAdditionOperators

    #region ISubtractionOperators
    public static Fixed128Q115 operator -(Fixed128Q115 left, Fixed128Q115 right)
    {
        return new(left.Bits - right.Bits);
    }
    #endregion ISubtractionOperators

    #region IBitwiseOperators
    public static Fixed128Q115 operator &(Fixed128Q115 left, Int128 right)
    {
        return new(left.Bits & right);
    }

    public static Fixed128Q115 operator |(Fixed128Q115 left, Int128 right)
    {
        return new(left.Bits | right);
    }

    public static Fixed128Q115 operator ^(Fixed128Q115 left, Int128 right)
    {
        return new(left.Bits ^ right);
    }

    public static Fixed128Q115 operator ~(Fixed128Q115 value)
    {
        return new(~value.Bits);
    }
    #endregion IBitwiseOperators

    #region IShiftOperators
    public static Fixed128Q115 operator <<(Fixed128Q115 value, int shiftAmount)
    {
        return new(value.Bits << shiftAmount);
    }

    public static Fixed128Q115 operator >>(Fixed128Q115 value, int shiftAmount)
    {
        return new(value.Bits >> shiftAmount);
    }

    public static Fixed128Q115 operator >>>(Fixed128Q115 value, int shiftAmount)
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
        return obj is Fixed128Q115 other && Bits == other.Bits;
    }

    public override int GetHashCode()
    {
        return Bits.GetHashCode();
    }
    #endregion
}