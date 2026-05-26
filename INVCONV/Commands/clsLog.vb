Public Class clsLog

    '設定ファイル情報
    Public Shared IniFile As clsIniFile = New clsIniFile()

    ''' <summary>
    ''' ログ出力
    ''' </summary>
    ''' <param name="anCommand"></param>
    ''' <param name="anFunction"></param>
    ''' <param name="anMessage"></param>
    ''' <param name="anLogLevel"></param>
    ''' <remarks></remarks>
    Public Shared Sub write(ByVal anCommand As String, ByVal anFunction As String, ByVal anMessage As String, Optional ByVal anLogLevel As String = clsDefine.LogLevel.Info)

        'Debug用ログ And 設定ファイル≠Debug
        If anLogLevel = clsDefine.LogLevel.Debug And IniFile.LogLevel <> clsDefine.LogLevel.Debug Then
            'ログ出力しない
            Exit Sub
        End If

        Dim LogFile As String = GetLogFilePath()

        '--20160318 ログフォルダエラー
        Dim LogFolder As String = System.IO.Path.GetDirectoryName(LogFile)
        If Not System.IO.Directory.Exists(LogFolder) Then
            'Dim di As System.IO.DirectoryInfo = System.IO.Directory.CreateDirectory(LogFolder)
            MsgBox("出力先Logフォルダが見つかりません", MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
        End If
        '--

        If System.IO.File.Exists(LogFile) Then
            Dim dtUpdate As DateTime = System.IO.File.GetLastWriteTime(LogFile)
            If dtUpdate.Month <> Now.Month Then
                'ログファイル切替
                Try
                    Dim bklogfile As String = System.IO.Path.GetDirectoryName(LogFile)
                    bklogfile = bklogfile & "\" & System.IO.Path.GetFileNameWithoutExtension(LogFile)
                    bklogfile = bklogfile & "_bk.log"
                    If System.IO.File.Exists(bklogfile) Then
                        System.IO.File.Delete(bklogfile)
                    End If
                    System.IO.File.Move(LogFile, bklogfile)
                Catch ex As Exception
                    anMessage = "<<Log Backup Error>>" & anMessage
                End Try
            End If
        End If

        Using writer As System.IO.StreamWriter = New System.IO.StreamWriter(LogFile, True, System.Text.Encoding.UTF8)
            Dim sStr As String = ""
            Dim sMes As String = ""

            sStr += Now.ToString("yyyy/MM/dd HH:mm:ss,")
            sStr += anCommand + ","
            sStr += anFunction + ","
            sStr += anMessage + ","

            writer.WriteLine(sStr)
        End Using

    End Sub

    Private Shared Function GetLogFilePath() As String

        '実行パス
        Dim pathExecute As String = System.Reflection.Assembly.GetExecutingAssembly().Location
        pathExecute = System.IO.Path.GetDirectoryName(pathExecute)

        'ログファイルのフルパス作成
        pathExecute.TrimEnd("\")
        'Dim pathIniFile As String = pathExecute & "\" & clsDefine.LOG_FILE_NAME
        Dim pathIniFile As String = pathExecute & "\" & clsDefine.LOG_FOLDER_NAME & "\" & IniFile.LogFileName
        Return pathIniFile

    End Function

    Public Shared Sub purge(ByVal anLogRetentionPeriod As Integer)

        '実行パス
        Dim pathExecute As String = System.Reflection.Assembly.GetExecutingAssembly().Location
        pathExecute = System.IO.Path.GetDirectoryName(pathExecute)

        'ログファイルフォルダ
        Dim logfolder As String = pathExecute & "\" & clsDefine.LOG_FOLDER_NAME
        Dim files As String() = System.IO.Directory.GetFiles(logfolder, "*.log", System.IO.SearchOption.AllDirectories)
        For Each file As String In files
            Dim filewithoutextension As String = System.IO.Path.GetFileNameWithoutExtension(file)

            Dim limitdate1 As Date = Now.AddDays(IniFile.LogRetentionPeriod * -1)
            Dim limitdate2 As String = limitdate1.ToString("yyyyMMdd")
            If filewithoutextension < limitdate2 Then

                Try
                    System.IO.File.Delete(file)
                Catch ex As Exception

                End Try

            End If
        Next

    End Sub
End Class
