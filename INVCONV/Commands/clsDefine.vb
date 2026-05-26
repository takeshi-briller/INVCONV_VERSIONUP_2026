''' <summary>
''' 
''' 定数
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsDefine

    'プログラム名
    Public Const PROGRAM_NAME As String = "CAD変換"

    'プログラムID
    Public Const PROGRAM_ID As String = "INVCONV"

    '設定ファイル(INIファイル)
    Public Const INI_INVCONV As String = "invconv.ini"

    '設定ファイルセクション
    Public Structure IniFileInventorSection
        Public Const SECTION_INVENTOR As String = "INVENTOR"
        Public Const KEY_WORK As String = "WORK"                            '作業フォルダ
        Public Const KEY_OUTPUT_DOCUWORKS As String = "OUTPUT_DOCUWORKS"    'Docuworks用配置フォルダ
        Public Const KEY_OUTPUT_CSV As String = "OUTPUT_CSV"                '属性CSV用配置フォルダ
        Public Const KEY_DXF_INI As String = "DXF_INI"                      'DXF変換設定ファイル
        Public Const KEY_DOCUWORKS_PRINTER As String = "DOCUWORKS_PRINTER"                  'Docuworksプリンタ名
        Public Const KEY_APPLICATION_PROTOCOL_TYPE As String = "APPLICATION_PROTOCOL_TYPE"  'STEPバージョン
        Public Const KEY_TOLERANCE As String = "TOLERANCE"                                  'STEP公差
        Public Const KEY_LOGLEVEL As String = "LOG_LEVEL"                                   'ログレベル
        Public Const KEY_LOG_RETENTION_PERIOD As String = "LOG_RETENTION_PERIOD"            'ログ保存期間
    End Structure

    'デフォルト値
    Public Const STATUS_DEFAULT As String = "default"

    'ログレベル値
    Public Structure LogLevel
        Public Const Info As String = "Info"
        Public Const Debug As String = "Debug"
    End Structure

    'ログファイル→yyyymmdd.log(clsIniFile)に変更
    'Public Const LOG_FILE_NAME As String = "invconv.log"

    'ログフォルダ
    Public Const LOG_FOLDER_NAME As String = "log"

    ''XDW
    'Public Structure XdwPublish
    '    Public Const PRINTER As String = "Microsoft XPS Document Writer"   'DocuWorks Printer名
    'End Structure

    'iProperty
    Public Structure iPropertyName
        Public Const P01 As String = "01_名称"
        Public Const P02 As String = "02_品名"
        Public Const P03 As String = "03_図番"
        Public Const P04 As String = "04_改定No."
        Public Const P05 As String = "05_材質"
        Public Const P06 As String = "06_台数"
        Public Const P07 As String = "07_表面処理"
        Public Const P08 As String = "08_設計者"
        Public Const P09 As String = "09_設計作図日"
        Public Const P10 As String = "10_製図者"
        Public Const P11 As String = "11_製図作図日"
        Public Const P12 As String = "12_備考"
        Public Const P13 As String = "13_メーカー名"
        Public Const P14 As String = "14_重量"
        Public Const P15 As String = "15_表面積"
        Public Const P16 As String = "16_分類記号"
        Public Const P17 As String = "17_型番"
        Public Const P18 As String = "18_改訂理由"
        Public Const P19 As String = "19_出図確認"
        Public Const P20 As String = "20_尺度"
    End Structure

    '属性CSVヘッダー
    Public Structure CsvHeaderName
        Public Const P01 As String = "Meisho"
        Public Const P02 As String = "Hinmei"
        Public Const P03 As String = "Zuban"
        Public Const P04 As String = "KaiteiNo"
        Public Const P05 As String = "Zaishitsu"
        Public Const P06 As String = "Daisu"
        Public Const P07 As String = "Hyomenshori"
        Public Const P08 As String = "Sekkeisya"
        Public Const P09 As String = "SekkeiDate"
        Public Const P10 As String = "Seizusha"
        Public Const P11 As String = "SeizuDate"
        Public Const P12 As String = "Biko"
        Public Const P13 As String = "Mekamei"
        Public Const P14 As String = "Juryo"
        Public Const P15 As String = "Hyoumenseki"
        Public Const P16 As String = "Bunruikigo"
        Public Const P17 As String = "Kataban"
        Public Const P18 As String = "Kaiteiriyu"
        Public Const P19 As String = "Syutsuzukakunin"
        Public Const P20 As String = "Shakudo"
    End Structure

    '一般メッセージ
    Public Structure InfoMessage
        Public Const I0010 As String = "Inventor CAD変換を開始しますか？"
        Public Const I0020 As String = "設定ファイルを読み込み中…"
        Public Const I0021 As String = "DocuWorks変換中…"
        Public Const I0022 As String = "DXF変換中…"
        Public Const I0023 As String = "モデルファイルOpen中…"
        Public Const I0024 As String = "STEP変換中…"
        Public Const I0025 As String = "属性出力中…"
        Public Const I0026 As String = "ファイル添付中…"
        Public Const I0027 As String = "ファイル配置中…"
        Public Const I0028 As String = "処理が完了しました"
    End Structure

    'エラーメッセージ
    Public Structure ErrMessage
        Public Const E0010 As String = "図面(idw)ファイルではありません。"
        Public Const E0011 As String = "図面ファイルにビューが存在しません。"
        Public Const E0012 As String = "設定ファイルの取得に失敗しました。"
        Public Const E0013 As String = "アクティブな図面の取得に失敗しました。"
        Public Const E0020 As String = "DocuWorksプリンタが存在しません。"
        Public Const E0021 As String = "DocuWorksファイルへの変換に失敗しました。"
        Public Const E0030 As String = "DXF変換設定ファイルが存在しません。"
        Public Const E0031 As String = "DXFファイルへの変換に失敗しました。"
        Public Const E0040 As String = "モデル(iam/ipt)ファイルが存在しません。"
        Public Const E0041 As String = "モデルファイルのOpenに失敗しました。"
        Public Const E0042 As String = "モデルファイルのCloseに失敗しました。"
        Public Const E0050 As String = "STEPファイルへの変換に失敗しました。"
        Public Const E0060 As String = "モデルファイルからiPropertyの取得に失敗しました。"
        Public Const E0061 As String = "属性ファイル出力に失敗しました。"
        Public Const E0062 As String = "iProperty「04_改定No.」の内容が不正です。"
        Public Const E0063 As String = "モデルファイルの取得に失敗しました。"
        Public Const E0070 As String = "DocuWorksファイルへのDXF,STEPファイル添付に失敗しました。"
        Public Const E0080 As String = "配置先が存在しないか、アクセスできません。"
        Public Const E0081 As String = "配置先へDocuWorksファイル、属性ファイルのコピーに失敗しました。"
    End Structure

End Class
