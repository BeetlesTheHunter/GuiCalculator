# CalcCore

文字列の数式を計算する

## 使い方

1. ファイルの先頭に `using CalcCore;` を記述します。
2. `CalcCore.CalcCore` 型のインスタンスを作成します。
3. `CalculateExpression(string expression)` を呼び出します（戻り値は `CalcCore.Result<string>` です）。

### 基本的な例
```csharp
using System;
using CalcCore;

public class Program
{
    static void Main(string[] args)
    {
        var calcCore = new CalcCore.CalcCore();
        Result<string> result = calcCore.CalculateExpression("1 + 1");

        Console.WriteLine(result.Value); // "2" を出力
    }
}



```

## 戻り値 (`Result<string>`) について

`Result<string>` には以下の3つのプロパティがあります。

* `IsOkay` (`bool`): 計算が成功した場合は `true`、エラーが発生した場合は `false`
* `Value` (`string`): 計算結果（`IsOkay` が `true` の場合のみ有効。エラー時は `null` または空文字）
* `Message` (`string`): エラーメッセージ（`IsOkay`gが`false`の場合のみ有効）

`Value` を参照する前に、必ず `IsOkay` が `true` であることを確認してください。

### エラーハンドリングの例

```csharp
using System;
using CalcCore;

public class Program
{
    static void Main(string[] args)
    {
        var calcCore = new CalcCore.CalcCore();
        Result<string> result = calcCore.CalculateExpression("1 + 1");

        if (result.IsOkay)
        {
            Console.WriteLine(result.Value); // 計算結果を出力
        }
        else
        {
            Console.WriteLine(result.Message); // エラー文を出力
        }
    }
}
```

## サポートされている演算子・仕様

* **対応演算子:** `+`, `-`, `*`, `/` *(※実際の仕様に合わせて調整してください)*
* **数値形式:** 整数、小数 *(※実際の仕様に合わせて調整してください)*
  
## 既知の不具合 

* **スペースなしの引き算でエラーが発生する:** `"5-3"` のように数値とマイナス記号（`-`）の間にスペースがない場合、計算エラー（`IsOkay == false`）になります。
  * **回避策:** `"5 - 3"` のように演算子の前後に半角スペースを入れることで正常に計算できます。 


