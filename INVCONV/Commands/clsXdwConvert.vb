''' <summary>
''' 
''' DocuWorks変換
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsXdwConvert

    'プロパティ
    Property Message As String                  'Exception Message
    Property FileName As String                 '変換されたxdwファイルのフルパス名

    '引数パラメータ
    Private invApp As Inventor.Application      'Inventor Application Object
    Private invDocument As Inventor.Document    'Inventor Document
    Private XdwOutPutFolder As String           '作業フォルダ

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <param name="Application">Inventor Application Object</param>
    ''' <param name="anDocument">Inventor Document</param>
    ''' <param name="anXdwOutPutFolder">作業フォルダ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal Application As Inventor.Application, ByVal anDocument As Inventor.Document, ByVal anXdwOutPutFolder As String)

        invApp = Application
        invDocument = anDocument
        XdwOutPutFolder = anXdwOutPutFolder
        If Right(XdwOutPutFolder, 1).CompareTo("\") <> 0 Then
            XdwOutPutFolder = XdwOutPutFolder & "\"
        End If

        Message = ""
        FileName = ""

    End Sub

    ''' <summary>
    ''' 変換処理(印刷)
    ''' </summary>
    ''' <param name="anPrinter">Docuworksプリンタ名</param>
    ''' <param name="anPaperSize">用紙サイズ</param>
    ''' <param name="anScaleMode">スケール</param>
    ''' <param name="anOrientation">方向</param>
    ''' <param name="anStepFileName">ファイル名(フォルダ無)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function PublishExecute(ByVal anPrinter As String, _
                                   ByVal anPaperSize As Inventor.PaperSizeEnum, _
                                   ByVal anScaleMode As Inventor.PrintScaleModeEnum, _
                                   ByVal anOrientation As Inventor.PrintOrientationEnum, _
                                   ByVal anStepFileName As String) As Boolean

        PublishExecute = False

        clsLog.write("clsXdwConvert", "PublishExecute", "Start", clsDefine.LogLevel.Debug)

        Try

            '図面
            If invApp.ActiveDocument.DocumentType = Inventor.DocumentTypeEnum.kDrawingDocumentObject Then

                'アクティブ図面セット
                Dim oDrgDoc As Inventor.DrawingDocument
                'oDrgDoc = invApp.ActiveDocument
                oDrgDoc = invDocument

                Dim oDrgPrintMgr As Inventor.DrawingPrintManager
                oDrgPrintMgr = oDrgDoc.PrintManager

                'プリンタセット
                'oDrgPrintMgr.Printer = "Microsoft XPS Document Writer"
                'oDrgPrintMgr.Printer = clsDefine.XdwPublish.PRINTER
                oDrgPrintMgr.Printer = anPrinter

                '用紙サイズ、スケール
                'oDrgPrintMgr.ScaleMode = Inventor.PrintScaleModeEnum.kPrintBestFitScale
                oDrgPrintMgr.ScaleMode = anScaleMode
                'oDrgPrintMgr.PaperSize = Inventor.PaperSizeEnum.kPaperSizeA4
                oDrgPrintMgr.PaperSize = anPaperSize
                'oDrgPrintMgr.PrintRange = kPrintAllSheets
                oDrgPrintMgr.PrintRange = Inventor.PrintRangeEnum.kPrintCurrentSheet
                'oDrgPrintMgr.Orientation = Inventor.PrintOrientationEnum.kLandscapeOrientation
                oDrgPrintMgr.Orientation = anOrientation
                'oDrgPrintMgr.SubmitPrint

                '変換ファイル名
                FileName = XdwOutPutFolder & anStepFileName

                clsLog.write("clsXdwConvert", "PublishExecute", "Printer:" & oDrgPrintMgr.Printer.ToString(), clsDefine.LogLevel.Debug)
                clsLog.write("clsXdwConvert", "PublishExecute", "ScaleMode:" & oDrgPrintMgr.ScaleMode.ToString(), clsDefine.LogLevel.Debug)
                clsLog.write("clsXdwConvert", "PublishExecute", "PaperSize:" & oDrgPrintMgr.PaperSize.ToString(), clsDefine.LogLevel.Debug)
                clsLog.write("clsXdwConvert", "PublishExecute", "PrintRange:" & oDrgPrintMgr.PrintRange.ToString(), clsDefine.LogLevel.Debug)
                clsLog.write("clsXdwConvert", "PublishExecute", "Orientation:" & oDrgPrintMgr.Orientation.ToString(), clsDefine.LogLevel.Debug)
                clsLog.write("clsXdwConvert", "PublishExecute", "OutPutFile:" & FileName, clsDefine.LogLevel.Debug)

                'oDrgPrintMgr.PrintToFile("C:\\Project\\SWS\\Test\\printtest.xps")
                'oDrgPrintMgr.PrintToFile(FileName)
                oDrgPrintMgr.SubmitPrint()

                clsLog.write("clsXdwConvert", "PublishExecute", "Publish completion", clsDefine.LogLevel.Debug)

            Else

                clsLog.write("clsXdwConvert", "PublishExecute", "Error:図面ファイルではありません。")
                Message = "図面ファイルではありません。"
                Exit Function

            End If
        Catch ex As Exception

            clsLog.write("clsXdwConvert", "PublishExecute", "Error:" & ex.Message)
            Message = ex.Message
            Exit Function

        End Try

        PublishExecute = True

    End Function

    ''' <summary>
    ''' Docuworks出力先をレジストリに書き込み(REG_SZ)
    ''' </summary>
    ''' <param name="anSubKey"></param>
    ''' <param name="anKeyName"></param>
    ''' <param name="anValue"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function SaveCurrentUserSetting(ByVal anSubKey As String, ByVal anKeyName As String, ByVal anValue As String) As Boolean
        SaveCurrentUserSetting = False

        Try
            Dim regkey As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(anSubKey)
            regkey.SetValue(anKeyName, anValue)
            regkey.Close()
        Catch ex As Exception
            clsLog.write("clsXdwConvert", "SaveCurrentUserSetting", "Error:" & ex.Message)
            Message = ex.Message
            Exit Function
        End Try

        SaveCurrentUserSetting = True
    End Function

End Class
