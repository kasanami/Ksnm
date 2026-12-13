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
public readonly struct UFixed128Q115 :
    IComparisonOperators<UFixed128Q115, UFixed128Q115, bool>,
    IAdditionOperators<UFixed128Q115, UFixed128Q115, UFixed128Q115>,
    ISubtractionOperators<UFixed128Q115, UFixed128Q115, UFixed128Q115>,
    IBitwiseOperators<UFixed128Q115, UInt128, UFixed128Q115>,
    IShiftOperators<UFixed128Q115, int, UFixed128Q115>
{
    /// <summary>
    /// 小数部のビット数(128 - 13)
    /// </summary>
    public const int FractionLength = 115;
    public static readonly UInt128 FractionMask = (UInt128.One << FractionLength) - 1;
    public static readonly UFixed128Q115 Two = new(2, 0);
    public static readonly UFixed128Q115 One = new(1, 0);
    public static readonly UFixed128Q115 Zero = new();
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
    public UFixed128Q115()
    {
        Bits = UInt128.Zero;
    }
    /// <summary>
    /// ビットを指定
    /// </summary>
    /// <param name="bits"></param>
    public UFixed128Q115(UInt128 bits)
    {
        Bits = bits;
    }
    /// <summary>
    /// 整数部と小数部を個別に指定
    /// </summary>
    /// <param name="integer">整数部</param>
    /// <param name="fraction">小数部</param>
    public UFixed128Q115(UInt128 integer, UInt128 fraction)
    {
        Bits = integer << FractionLength;
        Bits |= fraction;
    }
    #endregion コンストラクタ

    #region 型変換
    public static explicit operator UFixed128Q115(UInt128 value)
    {
        return new UFixed128Q115(value, UInt128.Zero);
    }
    public static explicit operator double(UFixed128Q115 value)
    {
        return (double)value.Bits / (double)One.Bits;
    }
    public static explicit operator UFixed128Q115(UFixed128Q112 value)
    {
        return new UFixed128Q115(value.Bits << 3);
    }
    #endregion 型変換

    #region IComparisonOperators
    public static bool operator >(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits > right.Bits;
    }

    public static bool operator >=(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits >= right.Bits;
    }

    public static bool operator <(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits < right.Bits;
    }

    public static bool operator <=(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits <= right.Bits;
    }

    public static bool operator ==(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits == right.Bits;
    }

    public static bool operator !=(UFixed128Q115 left, UFixed128Q115 right)
    {
        return left.Bits != right.Bits;
    }
    #endregion IComparisonOperators

    #region IAdditionOperators
    public static UFixed128Q115 operator +(UFixed128Q115 left, UFixed128Q115 right)
    {
        return new(left.Bits + right.Bits);
    }
    #endregion IAdditionOperators

    #region ISubtractionOperators
    public static UFixed128Q115 operator -(UFixed128Q115 left, UFixed128Q115 right)
    {
        return new(left.Bits - right.Bits);
    }
    #endregion ISubtractionOperators

    #region IBitwiseOperators
    public static UFixed128Q115 operator &(UFixed128Q115 left, UInt128 right)
    {
        return new(left.Bits & right);
    }

    public static UFixed128Q115 operator |(UFixed128Q115 left, UInt128 right)
    {
        return new(left.Bits | right);
    }

    public static UFixed128Q115 operator ^(UFixed128Q115 left, UInt128 right)
    {
        return new(left.Bits ^ right);
    }

    public static UFixed128Q115 operator ~(UFixed128Q115 value)
    {
        return new(~value.Bits);
    }
    #endregion IBitwiseOperators

    #region IShiftOperators
    public static UFixed128Q115 operator <<(UFixed128Q115 value, int shiftAmount)
    {
        return new(value.Bits << shiftAmount);
    }

    public static UFixed128Q115 operator >>(UFixed128Q115 value, int shiftAmount)
    {
        return new(value.Bits >> shiftAmount);
    }

    public static UFixed128Q115 operator >>>(UFixed128Q115 value, int shiftAmount)
    {
        return new(value.Bits >>> shiftAmount);
    }
    #endregion IShiftOperators

    #region Object
    public override string ToString()
    {
        return ((double)this).ToString();
    }
    public override bool Equals(object? obj)
    {
        return obj is UFixed128Q115 other && Bits == other.Bits;
    }

    public override int GetHashCode()
    {
        return Bits.GetHashCode();
    }
    #endregion
}