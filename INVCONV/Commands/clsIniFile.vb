Imports System.Runtime.InteropServices
''' <summary>
''' 
''' 設定ファイル
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsIniFile

    'プロパティ
    Property Message As String          'Exception Message

    ' 設定ファイル項目プロパティ
    Property DxfIniFile As String               'DXF変換設定ファイル
    Property WorkFolder As String               '作業フォルダ
    Property OutputDocuworksFolder As String    'Docuworks用配置フォルダ
    Property OutputCsvFolder As String          '属性CSV用配置フォルダ
    Property DocuworksPrinter As String         'Docuworksプリンタ名
    Property ApplicationProtocolType As Integer 'STEPバージョン
    Property Tolerance As Double                '公差
    Property LogLevel As String                 'ログレベル(Info/Debug)
    Property LogRetentionPeriod As Integer      'ログ保存期間(単位：日)

    ' 設定ファイル以外の項目プロパティ
    Property LogFileName As String      'ログファイル名

    'API
    <DllImport("KERNEL32.DLL")> _
    Public Shared Function WritePrivateProfileString( _
        ByVal lpAppName As String, _
        ByVal lpKeyName As String, _
        ByVal lpString As String, _
        ByVal lpFileName As String) As Integer
    End Function


    <DllImport("KERNEL32.DLL", CharSet:=CharSet.Auto)> _
    Public Shared Function GetPrivateProfileString( _
        ByVal lpAppName As String, _
        ByVal lpKeyName As String, ByVal lpDefault As String, _
        ByVal lpReturnedString As System.Text.StringBuilder, ByVal nSize As Integer, _
        ByVal lpFileName As String) As Integer
    End Function


    <DllImport("KERNEL32.DLL", CharSet:=CharSet.Auto)> _
    Public Shared Function GetPrivateProfileInt( _
        ByVal lpAppName As String, _
        ByVal lpKeyName As String, ByVal nDefault As Integer, _
        ByVal lpFileName As String) As Integer
    End Function

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()

        Message = ""

        DxfIniFile = ""
        WorkFolder = ""
        OutputDocuworksFolder = ""
        OutputCsvFolder = ""
        DocuworksPrinter = ""
        ApplicationProtocolType = -1
        Tolerance = 0
        LogLevel = "Info"
        LogRetentionPeriod = 90
        LogFileName = ""

    End Sub

    ''' <summary>
    ''' 設定ファイル読込
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ReadIniFile() As Boolean

        ReadIniFile = False

        Dim strFilePath As String = GetLocalPath(clsDefine.INI_INVCONV)
        If strFilePath = "" Then
            '-- 20160318 メッセージ内容変更
            'Message = "File Not Found:" + clsDefine.INI_INVCONV
            Message = "設定ファイルが見つかりません"
            '--
            Exit Function
        End If

        'DXF変換設定ファイル
        DxfIniFile = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_DXF_INI, clsDefine.INI_INVCONV)
        If DxfIniFile.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_DXF_INI
            Exit Function
        End If
        '存在チェック
        If Not System.IO.File.Exists(DxfIniFile) Then
            '-- 20160318 メッセージ内容変更
            'Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_DXF_INI
            Message = "指定されたファイルが見つかりません" + vbCrLf + "KEY:" + clsDefine.IniFileInventorSection.KEY_DXF_INI + vbCrLf + "値:" + DxfIniFile
            '--
            Exit Function
        End If

        '作業フォルダ
        WorkFolder = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_WORK, clsDefine.INI_INVCONV)
        If WorkFolder.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_WORK
            Exit Function
        End If
        '存在チェック
        If Not System.IO.Directory.Exists(WorkFolder) Then
            '-- 20160318 メッセージ内容変更
            'Dim di As System.IO.DirectoryInfo = System.IO.Directory.CreateDirectory(WorkFolder)
            Message = "指定されたパスが見つかりません" + vbCrLf + "KEY:" + clsDefine.IniFileInventorSection.KEY_WORK + vbCrLf + "値:" + WorkFolder
            Exit Function
            '--
        End If
        If Microsoft.VisualBasic.Right(WorkFolder, 1).CompareTo("\") <> 0 Then
            WorkFolder = WorkFolder & "\"
        End If

        'Docuworks用配置フォルダ
        OutputDocuworksFolder = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_OUTPUT_DOCUWORKS, clsDefine.INI_INVCONV)
        If OutputDocuworksFolder.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_DOCUWORKS
            Exit Function
        End If
        '存在チェック
        If Not System.IO.Directory.Exists(OutputDocuworksFolder) Then
            '-- 20160318 メッセージ内容変更
            'Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_DOCUWORKS
            Message = "指定されたパスが見つかりません" + vbCrLf + "KEY:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_DOCUWORKS + vbCrLf + "値:" + OutputDocuworksFolder
            '--
            Exit Function
        End If
        If Microsoft.VisualBasic.Right(OutputDocuworksFolder, 1).CompareTo("\") <> 0 Then
            OutputDocuworksFolder = OutputDocuworksFolder & "\"
        End If

        '属性CSV用配置フォルダ
        OutputCsvFolder = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_OUTPUT_CSV, clsDefine.INI_INVCONV)
        If OutputCsvFolder.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_CSV
            Exit Function
        End If
        '存在チェック
        If Not System.IO.Directory.Exists(OutputCsvFolder) Then
            '-- 20160318 メッセージ内容変更
            'Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_CSV
            Message = "指定されたパスが見つかりません" + vbCrLf + "KEY:" + clsDefine.IniFileInventorSection.KEY_OUTPUT_CSV + vbCrLf + "値:" + OutputCsvFolder
            '--
            Exit Function
        End If
        If Microsoft.VisualBasic.Right(OutputCsvFolder, 1).CompareTo("\") <> 0 Then
            OutputCsvFolder = OutputCsvFolder & "\"
        End If

        'Docuworksプリンタ名
        DocuworksPrinter = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_DOCUWORKS_PRINTER, clsDefine.INI_INVCONV)
        If DocuworksPrinter.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_DOCUWORKS_PRINTER
            Exit Function
        End If

        'STEPバージョン
        ApplicationProtocolType = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_APPLICATION_PROTOCOL_TYPE, clsDefine.INI_INVCONV)
        If ApplicationProtocolType < 0 Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_APPLICATION_PROTOCOL_TYPE
            Exit Function
        End If
        If ApplicationProtocolType < 2 Or ApplicationProtocolType > 4 Then
            Message = "KEY:" + clsDefine.IniFileInventorSection.KEY_APPLICATION_PROTOCOL_TYPE + " は2～4の範囲で設定してください。"
            Exit Function
        End If

        '公差
        Dim sRet As String = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_TOLERANCE, clsDefine.INI_INVCONV)
        If sRet.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_TOLERANCE
            Exit Function
        End If
        If Not Double.TryParse(sRet, Tolerance) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_TOLERANCE
            Exit Function
        End If
        If Tolerance < 0.00001 Or Tolerance > 0.001 Then
            Message = "KEY:" + clsDefine.IniFileInventorSection.KEY_TOLERANCE + " は0.00001～0.001の範囲で設定してください。"
            Exit Function
        End If

        'ログレベル
        LogLevel = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_LOGLEVEL, clsDefine.INI_INVCONV)
        If LogLevel.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_LOGLEVEL
            Exit Function
        End If
        If Not LogLevel.Equals(clsDefine.LogLevel.Info) And Not LogLevel.Equals(clsDefine.LogLevel.Debug) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_LOGLEVEL
            Exit Function
        End If

        'ログ保存期間
        sRet = GetIni(clsDefine.IniFileInventorSection.SECTION_INVENTOR, clsDefine.IniFileInventorSection.KEY_LOG_RETENTION_PERIOD, clsDefine.INI_INVCONV)
        If sRet.Equals(clsDefine.STATUS_DEFAULT) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_LOG_RETENTION_PERIOD
            Exit Function
        End If
        If Not Integer.TryParse(sRet, LogRetentionPeriod) Then
            Message = "KEY Error:" + clsDefine.IniFileInventorSection.KEY_LOG_RETENTION_PERIOD
            Exit Function
        End If

        'ログファイル名を確定する
        LogFileName = Now().ToString("yyyyMMdd") & ".log"

        ReadIniFile = True

    End Function

    ''' <summary>
    ''' INIファイルから参照したいキーの値を取得する
    ''' </summary>
    ''' <param name="ApName">セクション名</param>
    ''' <param name="KeyName">項目名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetIni(ByVal ApName As String, ByVal KeyName As String, ByVal FileName As String) As String

        Dim strResult As System.Text.StringBuilder = New System.Text.StringBuilder(256)
        Try
            Dim strFilePath As String = GetLocalPath(FileName)
            If strFilePath = "" Then
                GetIni = ""
                Exit Function
            End If

            Call GetPrivateProfileString(ApName, KeyName, clsDefine.STATUS_DEFAULT, strResult, strResult.Capacity, strFilePath)
        Catch ex As Exception
            GetIni = clsDefine.STATUS_DEFAULT
            Exit Function
        End Try

        GetIni = strResult.ToString()

    End Function

    ''' <summary>
    ''' INIファイルから参照したいキーの値を取得する
    ''' </summary>
    ''' <param name="ApName">セクション名</param>
    ''' <param name="KeyName">項目名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetIni2(ByVal ApName As String, ByVal KeyName As String, ByVal FileName As String) As String

        Dim iResult As Integer

        Try
            Dim strFilePath As String = GetLocalPath(FileName)
            If strFilePath = "" Then
                GetIni2 = -1
                Exit Function
            End If

            iResult = GetPrivateProfileInt(ApName, KeyName, -1, strFilePath)
        Catch ex As Exception
            GetIni2 = -1
            Exit Function
        End Try

        GetIni2 = iResult

    End Function

    ''' <summary>
    ''' 実行パスから設定ファイルのフルパスを取得
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetLocalPath(ByVal FileName As String) As String

        '実行パス
        Dim pathExecute As String = System.Reflection.Assembly.GetExecutingAssembly().Location
        pathExecute = System.IO.Path.GetDirectoryName(pathExecute)

        'INIファイルのフルパス作成
        pathExecute.TrimEnd("\")
        Dim pathIniFile As String = pathExecute & "\" & FileName

        If System.IO.File.Exists(pathIniFile) = False Then
            ' Not Found
            Return ""

        End If

        Return pathIniFile

    End Function


End Class
