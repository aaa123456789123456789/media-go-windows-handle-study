# Optional Media Go launcher / 専用ランチャー（任意）

[Report](README.md) · [日本語の報告書](README.ja.md) · [日本語の説明](#ja)

This is **reference source for experienced users**, not a general fix. The locally tested version had a fixed path. This version replaces it with an empty path and adds input checks. It compiled on the test PC but has not been run as published. No Sony software is included.

- Only for an existing, trusted local installation of Media Go 3.2 Build 191 matching the SHA-256 in [the source](MediaGoLauncher.cs). Do not bypass the check, obtain an unknown binary, or use administrator privileges.
- Back up the library and settings first. Turning off legacy write redirection can change which settings are visible or prevent saves. Playback was briefly tested with the flag off. Sync, transfers, metadata edits and long-term use were not tested.
- The helper starts Media Go normally, then disables virtualization on the child process and checks it again. It cannot cover activity before the first change. It does not change Windows policy, patch the player or remain running. It refuses to modify an existing session. Its messages are mostly in Japanese.
- If verification fails, the player may still be open. Exit via File → Exit. To return to ordinary behavior, use the original shortcut next time. This does not undo file changes or clear old handles.

### Build locally (optional)

Review the source. Set the empty `Player` constant to the full path of the trusted installed MediaGo.exe on a local fixed drive. In a separate build folder containing the source, run the command below from ordinary PowerShell with the .NET Framework 4.x compiler. Close Media Go normally before starting the built launcher. If the compiler is missing or Windows shows a security warning, stop.

```powershell
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe' /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /r:System.Windows.Forms.dll /out:MediaGoLauncher.exe MediaGoLauncher.cs
```

<a id="ja"></a>

## 日本語の説明

技術者向けの[参考ソース](MediaGoLauncher.cs)です。動作確認した手元の版から固定パスを外し、入力チェックを加えました。公開用の版はコンパイルのみ確認し、実行試験はしていません。ソニー製のソフトは含みません。

- 信頼できる既存の Media Go 3.2 Build 191 で、ソース内の SHA-256 に一致する場合のみ対象です。照合を外したり、出所不明の本体を入手したり、管理者として実行したりしないでください。
- 事前にライブラリと設定をバックアップしてください。仮想化を切ることで以前の設定が見えなくなったり、保存できなくなったりする可能性があります。仮想化オフでの短時間の再生は確認しましたが、同期・転送・タグ編集・長期使用は未検証です。
- 通常起動後、起動した本体だけの仮想化をオフにして再確認します。切り替え前の処理には効きません。Windows のポリシーや本体を変更せず、常駐もしません。起動済みの Media Go には適用しません。
- 確認に失敗しても本体が開いている場合があります。「ファイル → 終了」で閉じてください。次回、元のアイコンで起動すれば通常の動作に戻ります。書き込み済みデータの復元や、蓄積済みハンドルの解放は行いません。

ビルドする場合はソースを確認し、空欄の `Player` に、内蔵ドライブにある信頼済みの MediaGo.exe の絶対パスを指定します。ソースを置いた専用の作業フォルダーで、通常権限の PowerShell から上記コマンドを実行します。コンパイラーがない場合やセキュリティの警告が出た場合は中止してください。起動前に Media Go を通常終了してください。
