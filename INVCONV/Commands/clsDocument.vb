Imports System.Collections.Generic

''' <summary>
''' 
''' Inventor Document
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsDocument

    'プロパティ
    Property Message As String                          'Exception Message
    Property Document As Inventor.Document              'ドキュメント
    Property DocumentType As Inventor.DocumentTypeEnum  'ドキュメントタイプ(iam/ipt/idw)
    Property FileName As String

    Property Already As Boolean                         '既にOpen中フラグ(True:既にOpen中/False:まだOpenしていない)
    Property Views As List(Of String)                   '図面内の対象Viewのモデルファイルパス

    '図面用プロパティ
    Property Sheet As Inventor.Sheet
    Property Size As Inventor.PaperSizeEnum
    Property Orientation As Inventor.PrintOrientationEnum
    Property ScaleMode As Inventor.PrintScaleModeEnum

    '(属性)iPropertry用プロパティ
    Property P01_MEISHO As String
    Property P02_HINMEI As String
    Property P03_ZUBAN As String
    Property P04_KAITEI_NO As String
    Property P05_ZAISHITSU As String
    Property P06_DAISU As String
    Property P07_HYOMEN_SYORI As String
    Property P08_SEKKEI_SYA As String
    Property P09_SEKKEI_SAKUZUBI As String
    Property P10_SEIZU_SYA As String
    Property P11_SEIZU_SAKUZUBI As String
    Property P12_BIKO As String
    Property P13_MAKER As String
    Property P14_JYURYO As String
    Property P15_HYOMENSEKI As String
    Property P16_BUNRUI_KIGO As String
    Property P17_KATABAN As String
    Property P18_KAITEI_RIYU As String
    Property P19_SYUTSUZU_KAKUNIN As String
    Property P20_SYAKUDO As String

    'ドキュメント(種類別)
    Private AssemblyDocument As Inventor.AssemblyDocument
    Private PartDocument As Inventor.PartDocument
    Private DrawingDocument As Inventor.DrawingDocument

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()

        DocumentType = Inventor.DocumentTypeEnum.kNoDocument
        Document = Nothing
        Already = False

        FileName = ""
        Sheet = Nothing
        Size = Nothing
        Orientation = Nothing
        ScaleMode = Nothing
        Views = New List(Of String)

        '属性
        P01_MEISHO = ""
        P02_HINMEI = ""
        P03_ZUBAN = ""
        P04_KAITEI_NO = ""
        P05_ZAISHITSU = ""
        P06_DAISU = ""
        P07_HYOMEN_SYORI = ""
        P08_SEKKEI_SYA = ""
        P09_SEKKEI_SAKUZUBI = ""
        P10_SEIZU_SYA = ""
        P11_SEIZU_SAKUZUBI = ""
        P12_BIKO = ""
        P13_MAKER = ""
        P14_JYURYO = ""
        P15_HYOMENSEKI = ""
        P16_BUNRUI_KIGO = ""
        P17_KATABAN = ""
        P18_KAITEI_RIYU = ""
        P19_SYUTSUZU_KAKUNIN = ""
        P20_SYAKUDO = ""

    End Sub

    ''' <summary>
    ''' モデルファイルOpen
    ''' </summary>
    ''' <param name="anInvApp"></param>
    ''' <param name="anFileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function Open(ByVal anInvApp As Inventor.Application, ByVal anFileName As String, ByRef anFlgOpen As Integer) As Boolean

        Open = False

        clsLog.write("clsDocument", "Open", "FileName:" & anFileName, clsDefine.LogLevel.Debug)

        Dim arDocument As Inventor.Document = Nothing

        FileName = anFileName
        'ファイルの存在チェック
        If Not System.IO.File.Exists(FileName) Then
            'ErrMessage = "File Not Found"
            Message = "File Not Found"
            clsLog.write("clsDocument", "Open", "Error:File Not Found")
            Exit Function
        End If

        '20160830↓
        'Open済のモデルか確認
        Dim visDocuments As Inventor.DocumentsEnumerator = Nothing
        visDocuments = anInvApp.Documents.VisibleDocuments
        For i = 1 To visDocuments.Count
            If visDocuments(i).FullFileName.ToUpper = FileName.ToUpper Then
                arDocument = visDocuments(i)
                Exit For
            End If
        Next
        '20160830↑

        '拡張子
        Dim DocExt As String = IO.Path.GetExtension(FileName)

        If DocExt.ToUpper().Equals(".IAM") Then
            '組図
            Try
                If arDocument Is Nothing Then
                    AssemblyDocument = anInvApp.Documents.Open(FileName, True)
                Else
                    AssemblyDocument = arDocument
                    AssemblyDocument.Activate() '20160830
                    anFlgOpen = 1               'Open済 20160830
                End If
                DocumentType = Inventor.DocumentTypeEnum.kAssemblyDocumentObject
                Document = AssemblyDocument

                'iPropert情報取得
                If Not GetModelDocumentProperty(AssemblyDocument) Then
                    Exit Function
                End If

            Catch ex As Exception
                Message = ex.Message
                If Not Already Then
                    Close()
                End If
                Exit Function
            End Try

        ElseIf DocExt.ToUpper().Equals(".IPT") Then
            '部品
            Try
                If arDocument Is Nothing Then
                    PartDocument = anInvApp.Documents.Open(FileName, True)
                Else
                    PartDocument = arDocument
                    PartDocument.Activate() '20160830
                    anFlgOpen = 1           'Open済 20160830
                End If
                DocumentType = Inventor.DocumentTypeEnum.kPartDocumentObject
                Document = PartDocument

                'iPropert情報取得
                If Not GetModelDocumentProperty(PartDocument) Then
                    Exit Function
                End If

            Catch ex As Exception
                Message = ex.Message
                If Not Already Then
                    Close()
                End If
                Exit Function
            End Try
        Else
            clsLog.write("clsDocument", "Open", "Error:モデルファイルではありません。")
            Message = "モデルファイルではありません。"
            DocumentType = Inventor.DocumentTypeEnum.kNoDocument
            Exit Function

        End If

        Open = True

    End Function

    ''' <summary>
    ''' ActiveDocumentの取得
    ''' 図面(idw)以外はエラー
    ''' </summary>
    ''' <param name="anInvApp"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetActiveDocument(ByVal anInvApp As Inventor.Application) As Boolean

        GetActiveDocument = False

        clsLog.write("clsDocument", "GetActiveDocument", "", clsDefine.LogLevel.Debug)

        Try
            Already = True
            Document = anInvApp.ActiveDocument
            DrawingDocument = Document

            If Not Document.DocumentType = Inventor.DocumentTypeEnum.kDrawingDocumentObject Then
                'アクティブドキュメントがidwではない
                Message = "図面ファイルではありません。"
                Exit Function
            End If

            'プロパティ値
            DocumentType = Document.DocumentType
            Sheet = Document.ActiveSheet
            Orientation = Sheet.Orientation
            FileName = System.IO.Path.GetFileName(Document.FullFileName)
            'Sheetサイズ
            If Sheet.Size = Inventor.DrawingSheetSizeEnum.kA4DrawingSheetSize Then
                Size = Inventor.PaperSizeEnum.kPaperSizeA4
                ScaleMode = Inventor.PrintScaleModeEnum.kPrintFullScale
            ElseIf Sheet.Size = Inventor.DrawingSheetSizeEnum.kA3DrawingSheetSize Then
                Size = Inventor.PaperSizeEnum.kPaperSizeA3
                ScaleMode = Inventor.PrintScaleModeEnum.kPrintFullScale
            Else
                Size = Inventor.PaperSizeEnum.kPaperSizeA3
                ScaleMode = Inventor.PrintScaleModeEnum.kPrintBestFitScale
            End If

            clsLog.write("clsDocument", "GetActiveDocument", "File:" & FileName, clsDefine.LogLevel.Debug)
            clsLog.write("clsDocument", "GetActiveDocument", "Size:" & Size, clsDefine.LogLevel.Debug)
            clsLog.write("clsDocument", "GetActiveDocument", "Orientation:" & Orientation, clsDefine.LogLevel.Debug)

            '対象View
            For i = 1 To Sheet.DrawingViews.Count
                '対象Viewか判断
                If Sheet.DrawingViews.Item(i).ViewType = Inventor.DrawingViewTypeEnum.kStandardDrawingViewType Then
                    'モデルファイル名取得
                    clsLog.write("clsDocument", "GetActiveDocument", "ModelFile:" & Sheet.DrawingViews.Item(i).ReferencedFile.FullFileName, clsDefine.LogLevel.Debug)
                    Views.Add(Sheet.DrawingViews.Item(i).ReferencedFile.FullFileName)
                End If
            Next

            clsLog.write("clsDocument", "GetActiveDocument", "Model Count:" & Views.Count, clsDefine.LogLevel.Debug)

            'iProperty情報取得
            If Not GetModelDocumentProperty(DrawingDocument) Then
                Message = "iPropertyの取得に失敗しました。"
                Exit Function
            End If

        Catch ex As Exception
            Message = ex.Message
            Exit Function
        End Try

        GetActiveDocument = True

    End Function

    ''' <summary>
    ''' Close
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function Close() As Boolean

        Close = False

        clsLog.write("clsDocument", "Close", "", clsDefine.LogLevel.Debug)

        Try
            If DocumentType = Inventor.DocumentTypeEnum.kAssemblyDocumentObject Then
                If Not AssemblyDocument Is Nothing Then
                    AssemblyDocument.Close(True)
                End If
            ElseIf DocumentType = Inventor.DocumentTypeEnum.kPartDocumentObject Then
                If Not PartDocument Is Nothing Then
                    PartDocument.Close(True)
                End If
            ElseIf DocumentType = Inventor.DocumentTypeEnum.kDrawingDocumentObject Then
                If Not DrawingDocument Is Nothing Then
                    DrawingDocument.Close(True)
                End If
            Else
                Message = "Not Document Object"
                Exit Function
            End If
        Catch ex As Exception
            Message = ex.Message
            Exit Function
        End Try

        'DocumentType = Inventor.DocumentTypeEnum.kNoDocument
        'Document = Nothing
        Close = True

    End Function

    ''' <summary>
    ''' iPropert情報取得
    ''' </summary>
    ''' <param name="anDocument"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetModelDocumentProperty(ByVal anDocument As Inventor.Document) As Boolean
        GetModelDocumentProperty = False

        For Each PropSet As Inventor.PropertySet In anDocument.PropertySets
            'Property情報抽出
            DrawingProp2ThisProp(PropSet)
        Next

        GetModelDocumentProperty = True

    End Function

    Private Sub DrawingProp2ThisProp(anPropSet As Inventor.PropertySet)

        For Each oProp As Inventor.Property In anPropSet

            If oProp.Name.Equals(clsDefine.iPropertyName.P01) Then
                If P01_MEISHO.Equals("") Then
                    P01_MEISHO = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P02) Then
                If P02_HINMEI.Equals("") Then
                    P02_HINMEI = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P03) Then
                If P03_ZUBAN.Equals("") Then
                    P03_ZUBAN = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P04) Then
                If P04_KAITEI_NO.Equals("") Then
                    P04_KAITEI_NO = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P05) Then
                If P05_ZAISHITSU.Equals("") Then
                    P05_ZAISHITSU = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P06) Then
                If P06_DAISU.Equals("") Then
                    P06_DAISU = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P07) Then
                If P07_HYOMEN_SYORI.Equals("") Then
                    P07_HYOMEN_SYORI = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P08) Then
                If P08_SEKKEI_SYA.Equals("") Then
                    P08_SEKKEI_SYA = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P09) Then
                If P09_SEKKEI_SAKUZUBI.Equals("") Then
                    '-- 20160318 日付型で1601/01/01は空白とする
                    'P09_SEKKEI_SAKUZUBI = oProp.Value
                    If TypeOf oProp.Value Is Date Then
                        Try
                            Dim dt As String = Format(oProp.Value, "yyyy/MM/dd")
                            If dt.Equals("1601/01/01") Then
                                P09_SEKKEI_SAKUZUBI = ""
                            Else
                                P09_SEKKEI_SAKUZUBI = dt
                            End If
                        Catch ex As Exception
                            P09_SEKKEI_SAKUZUBI = ""
                        End Try
                    Else
                        P09_SEKKEI_SAKUZUBI = oProp.Value
                    End If
                    '--
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P10) Then
                If P10_SEIZU_SYA.Equals("") Then
                    P10_SEIZU_SYA = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P11) Then
                If P11_SEIZU_SAKUZUBI.Equals("") Then
                    '-- 20160318 日付型で1601/01/01は空白とする
                    'P11_SEIZU_SAKUZUBI = oProp.Value
                    If TypeOf oProp.Value Is Date Then
                        Try
                            Dim dt As String = Format(oProp.Value, "yyyy/MM/dd")
                            If dt.Equals("1601/01/01") Then
                                P11_SEIZU_SAKUZUBI = ""
                            Else
                                P11_SEIZU_SAKUZUBI = dt
                            End If
                        Catch ex As Exception
                            P11_SEIZU_SAKUZUBI = ""
                        End Try
                    Else
                        P11_SEIZU_SAKUZUBI = oProp.Value
                    End If
                    '--
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P12) Then
                If P12_BIKO.Equals("") Then
                    P12_BIKO = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P13) Then
                If P13_MAKER.Equals("") Then
                    P13_MAKER = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P14) Then
                If P14_JYURYO.Equals("") Then
                    P14_JYURYO = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P15) Then
                If P15_HYOMENSEKI.Equals("") Then
                    P15_HYOMENSEKI = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P16) Then
                If P16_BUNRUI_KIGO.Equals("") Then
                    P16_BUNRUI_KIGO = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P17) Then
                If P17_KATABAN.Equals("") Then
                    P17_KATABAN = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P18) Then
                If P18_KAITEI_RIYU.Equals("") Then
                    P18_KAITEI_RIYU = oProp.Value
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P19) Then
                If P19_SYUTSUZU_KAKUNIN.Equals("") Then
                    If oProp.Value = True Then
                        P19_SYUTSUZU_KAKUNIN = "はい"
                    Else
                        P19_SYUTSUZU_KAKUNIN = "いいえ"
                    End If
                End If
            ElseIf oProp.Name.Equals(clsDefine.iPropertyName.P20) Then
                If P20_SYAKUDO.Equals("") Then
                    P20_SYAKUDO = oProp.Value
                End If
            End If
        Next

    End Sub

    '2016/08/30
    ''' <summary>
    ''' Document Active
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Active()
        Document.Activate()
    End Sub

End Class
