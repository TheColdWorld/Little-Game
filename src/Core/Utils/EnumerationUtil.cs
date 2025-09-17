using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheColdWorld.LittleGame.Core.Utils;

public static class EnumerationUtil
{
    public static TResult FirstOrThrow<TResult,TException>(this IEnumerable<TResult> source,Func<TException> exceptionConstucter) where TException : Exception
    {
        var result=source.TryGetFirst(out bool present);
        return !present ? throw exceptionConstucter() : result!;
    }
    public static TResult? TryGetFirst<TResult>(this IEnumerable<TResult> source,out bool found)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source is IList<TResult> list)
        {
            if(list.Count >0)
            {
                found = true;
                return list[0];
            }
        }
        else
        {
            using var enumerator = source.GetEnumerator();
            while (enumerator.MoveNext())
            {
                found = true;
                return enumerator.Current;  

            }
        }
        found = false;
        return default;
    }
    public static TResult LastOrThrow<TResult,TException>(this IEnumerable<TResult> source,Func<TException> exceptionConstucter)where TException : Exception
    {
        var r = source.TryGetLast(out bool present);
        return !present ? throw exceptionConstucter() : r!;
    }
    public static TResult? TryGetLast<TResult>(this IEnumerable<TResult> source, out bool found)    
    {
        if (source is IList<TResult> list)
        {
            if (list.Count > 0)
            {
                found = true;
                return list[^1];
            }
        }
        else
        {
            var enumerator = source.GetEnumerator();
            if(enumerator.MoveNext())
            {
                TResult result=enumerator.Current;
                while (enumerator.MoveNext()) result= enumerator.Current;
                found = true;
                return result;
            }
        }
        found = false;
        return default;
    }
    public static TResult FirstOrDefault<TResult>(this IEnumerable<TResult> source,Func<TResult> orElseGetter)
    {
        var rst=source.TryGetFirst(out bool present);
        return !present ? orElseGetter() : rst!;
    }
    public static TResult LastOrDefault<TResult>(this IEnumerable<TResult> source, Func<TResult> orElseGetter)
    {
        var rst = source.TryGetLast(out bool present);
        return !present ? orElseGetter() : rst!;
    }
}
