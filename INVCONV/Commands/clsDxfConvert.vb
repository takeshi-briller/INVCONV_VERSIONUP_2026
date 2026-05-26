''' <summary>
''' 
''' DXF変換
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsDxfConvert

    'プロパティ
    Property Message As String                  'Exception Message
    Property FileName As String                 '変換されたdxfファイルのフルパス名

    '引数パラメータ
    Private invApp As Inventor.Application      'Inventor Application Object
    Private invDocument As Inventor.Document    'Inventor Document
    Private DxfOutPutFolder As String           '作業フォルダ

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <param name="Application">Inventor Application Object</param>
    ''' <param name="anDocument">Inventor Document</param>
    ''' <param name="anDxfOutPutFolder">作業フォルダ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal Application As Inventor.Application, ByVal anDocument As Inventor.Document, ByVal anDxfOutPutFolder As String)

        invApp = Application
        invDocument = anDocument
        DxfOutPutFolder = anDxfOutPutFolder
        If Right(DxfOutPutFolder, 1).CompareTo("\") <> 0 Then
            DxfOutPutFolder = DxfOutPutFolder & "\"
        End If

        Message = ""
        FileName = ""

    End Sub

    ''' <summary>
    ''' 変換処理
    ''' </summary>
    ''' <param name="anDxfOutIni">DXF変換設定ファイル</param>
    ''' <param name="anDxfFileName">ファイル名(フォルダ無)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function PublishExecute(ByVal anDxfOutIni As String, ByVal anDxfFileName As String) As Boolean

        PublishExecute = False

        clsLog.write("clsDxfConvert", "PublishExecute", "Start", clsDefine.LogLevel.Debug)

        Try
            'Get the DXF translator Add-In.
            Dim DXFAddIn As Inventor.TranslatorAddIn
            DXFAddIn = invApp.ApplicationAddIns.ItemById("{C24E3AC4-122E-11D5-8E91-0010B541CD80}")

            'Set a reference to the active document (the document to be published).
            Dim oDocument As Inventor.Document
            'oDocument = invApp.ActiveDocument
            oDocument = invDocument

            Dim oContext As Inventor.TranslationContext
            oContext = invApp.TransientObjects.CreateTranslationContext
            oContext.Type = Inventor.IOMechanismEnum.kFileBrowseIOMechanism

            ' Create a NameValueMap object
            Dim oOptions As Inventor.NameValueMap
            oOptions = invApp.TransientObjects.CreateNameValueMap

            ' Create a DataMedium object
            Dim oDataMedium As Inventor.DataMedium
            oDataMedium = invApp.TransientObjects.CreateDataMedium

            ' Check whether the translator has 'SaveCopyAs' options
            If DXFAddIn.HasSaveCopyAsOptions(oDocument, oContext, oOptions) Then

                Dim strIniFile As String
                'strIniFile = "C:\\Project\\SWS\\Test\\tempDXFOut.ini"
                strIniFile = anDxfOutIni

                ' Create the name-value that specifies the ini file to use.
                oOptions.Value("Export_Acad_IniFile") = strIniFile
            End If

            '変換ファイル名
            FileName = DxfOutPutFolder & anDxfFileName

            'Set the destination file name
            'oDataMedium.FileName = "C:\\Project\\SWS\\Test\\tempdxfout.dxf"
            oDataMedium.FileName = FileName

            clsLog.write("clsDxfConvert", "PublishExecute", "DXF INI File:" & anDxfOutIni, clsDefine.LogLevel.Debug)
            clsLog.write("clsDxfConvert", "PublishExecute", "OutPutFile:" & FileName, clsDefine.LogLevel.Debug)

            'Publish document.
            Call DXFAddIn.SaveCopyAs(oDocument, oContext, oOptions, oDataMedium)

            clsLog.write("clsDxfConvert", "PublishExecute", "Publish completion", clsDefine.LogLevel.Debug)

        Catch ex As Exception

            clsLog.write("clsDxfConvert", "PublishExecute", "Error:" & ex.Message)
            Message = ex.Message
            Exit Function

        End Try

        PublishExecute = True

    End Function


End Class
