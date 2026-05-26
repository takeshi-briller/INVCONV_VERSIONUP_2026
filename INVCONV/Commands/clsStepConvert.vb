''' <summary>
''' 
''' STEP変換
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsStepConvert

    'プロパティ
    Property Message As String                  'Exception Message
    Property FileName As String                 '変換されたstepファイルのフルパス名

    '引数パラメータ
    Private invApp As Inventor.Application      'Inventor Application Object
    Private invDocument As Inventor.Document    'Inventor Document
    Private StepOutPutFolder As String          '作業フォルダ

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <param name="Application">Inventor Application Object</param>
    ''' <param name="anDocument">Inventor Document</param>
    ''' <param name="anStepOutPutFolder">作業フォルダ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal Application As Inventor.Application, ByVal anDocument As Inventor.Document, ByVal anStepOutPutFolder As String)

        invApp = Application
        invDocument = anDocument
        StepOutPutFolder = anStepOutPutFolder
        If Right(StepOutPutFolder, 1).CompareTo("\") <> 0 Then
            StepOutPutFolder = StepOutPutFolder & "\"
        End If

        Message = ""
        FileName = ""

    End Sub

    ''' <summary>
    ''' 変換処理
    ''' </summary>
    ''' <param name="anAPtype">Application Protocol Type</param>
    ''' <param name="anStepFileName">ファイル名(フォルダ無)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function PublishExecute(anAPtype As Integer, anTolerance As Double, ByVal anStepFileName As String) As Boolean

        PublishExecute = False

        clsLog.write("clsStepConvert", "PublishExecute", "Start", clsDefine.LogLevel.Debug)

        Try
            ' Get the STEP translator Add-In.
            Dim oSTEPTranslator As Inventor.TranslatorAddIn
            oSTEPTranslator = invApp.ApplicationAddIns.ItemById("{90AF7F40-0C01-11D5-8E83-0010B541CD80}")

            If oSTEPTranslator Is Nothing Then
                clsLog.write("clsStepConvert", "PublishExecute", "Error:Could not access STEP translator")
                Message = "Could not access STEP translator."
                Exit Function
            End If

            Dim oContext As Inventor.TranslationContext
            oContext = invApp.TransientObjects.CreateTranslationContext
            Dim oOptions As Inventor.NameValueMap
            oOptions = invApp.TransientObjects.CreateNameValueMap
            'If oSTEPTranslator.HasSaveCopyAsOptions(invApp.ActiveDocument, oContext, oOptions) Then
            If oSTEPTranslator.HasSaveCopyAsOptions(invDocument, oContext, oOptions) Then
                ' Set application protocol.
                ' 2 = AP 203 - Configuration Controlled Design
                ' 3 = AP 214 - Automotive Design
                'oOptions.Value("ApplicationProtocolType") = 3
                oOptions.Value("ApplicationProtocolType") = anAPtype

                '公差
                oOptions.Value("export_fit_tolerance") = anTolerance

                ' Other options...
                'oOptions.Value("Author") = ""
                'oOptions.Value("Authorization") = ""
                'oOptions.Value("Description") = ""
                'oOptions.Value("Organization") = ""

                oContext.Type = Inventor.IOMechanismEnum.kFileBrowseIOMechanism

                '変換ファイル名
                FileName = StepOutPutFolder & anStepFileName

                Dim oData As Inventor.DataMedium
                oData = invApp.TransientObjects.CreateDataMedium
                'oData.FileName = "C:\\Project\\SWS\\Test\\temptest.stp"
                oData.FileName = FileName

                clsLog.write("clsStepConvert", "PublishExecute", "OutPutFile:" & FileName, clsDefine.LogLevel.Debug)

                Call oSTEPTranslator.SaveCopyAs(invApp.ActiveDocument, oContext, oOptions, oData)

                clsLog.write("clsStepConvert", "PublishExecute", "Publish completion", clsDefine.LogLevel.Debug)

            End If
        Catch ex As Exception

            clsLog.write("clsStepConvert", "PublishExecute", "Error:" & ex.Message)
            Message = ex.Message
            Exit Function

        End Try

        PublishExecute = True

    End Function



End Class
