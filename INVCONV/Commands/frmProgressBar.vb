Imports System.Collections.Generic

''' <summary>
''' 
''' 進捗状況バー
''' 
''' </summary>
''' <remarks></remarks>
Public Class frmProgressBar

    Property invApp As Inventor.Application 'Inventor Application Object

    ''' <summary>
    ''' Form Load
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmProgressBar_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Me.lblMessage.Text = ""

    End Sub

    ''' <summary>
    ''' Form Shown
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmProgressBar_Shown(sender As System.Object, e As System.EventArgs) Handles MyBase.Shown

        '画面表示時に変換処理スレッド開始
        ProgressStart()

    End Sub

    ''' <summary>
    ''' Cancel押下
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnCancel_Click(sender As System.Object, e As System.EventArgs) Handles btnCancel.Click

        clsLog.write("frmProgressBar", "btnCancel_Click", "ConvertExecute Main Cancel")

        'If Not workerThread Is Nothing Then
        '    '変換処理スレッド停止
        '    workerThread.Abort()
        '    workerThread = Nothing
        'End If

        Me.Close()

    End Sub

    ''' <summary>
    ''' 変換処理メイン
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ConvertExecute()

        clsLog.write("frmProgressBar", "ConvertExecute", "ConvertExecute Main Start")

        '--------------------
        '設定ファイル読込
        '--------------------
        clsLog.write("frmProgressBar", "ConvertExecute", "ReadIniFile")
        lblMessage.Text = clsDefine.InfoMessage.I0020

        Dim IniFile As clsIniFile = New clsIniFile()
        If Not IniFile.ReadIniFile() Then
            '失敗
            '設定ファイルの取得に失敗しました。
            clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0012 & IniFile.Message)
            MsgBox(clsDefine.ErrMessage.E0012 & vbCrLf & IniFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
            ProgramErrored()
            Exit Sub
        End If

        'clsLogに設定ファイル情報をセット
        clsLog.IniFile = IniFile

        'ログ削除
        clsLog.purge(IniFile.LogRetentionPeriod)

        '作業フォルダクリア
        clsWorkFolder(IniFile.WorkFolder)

        '進捗率 10%
        ProgressBar1.Value = 10

        '--------------------
        'アクティブ図面情報取得
        '--------------------
        clsLog.write("frmProgressBar", "ConvertExecute", "GetActiveDocument")

        Dim acDoc As clsDocument = New clsDocument()
        If Not acDoc.GetActiveDocument(invApp) Then
            '失敗
            'アクティブな図面の取得に失敗しました。
            clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0013 & acDoc.Message)
            MsgBox(clsDefine.ErrMessage.E0013 & vbCrLf & acDoc.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
            ProgramErrored()
            Exit Sub
        End If

        If acDoc.Views.Count = 0 Then
            '図面ファイルにビューが存在しません。
            clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0011 & acDoc.Message)
            MsgBox(clsDefine.ErrMessage.E0011 & vbCrLf & acDoc.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
            ProgramErrored()
            Exit Sub
        End If

        If acDoc.DocumentType = Inventor.DocumentTypeEnum.kDrawingDocumentObject Then

            'ファイル名取得(フォルダ無、拡張子無)
            Dim DwgFileNameWithoutExtension As String
            DwgFileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(acDoc.FileName)

            '--------------------
            'XDW(Docuworks)変換
            '--------------------
            clsLog.write("frmProgressBar", "ConvertExecute", "XDW Convert Publish")
            lblMessage.Text = clsDefine.InfoMessage.I0021

            Dim xdwConv As clsXdwConvert = New clsXdwConvert(invApp, acDoc.Document, IniFile.WorkFolder)
            Dim XdwOutPutFolder As String = IniFile.WorkFolder
            'レジストリに出力先を書き込み

            '20230710レジストリ値変更
            If Not xdwConv.SaveCurrentUserSetting("Software\FUJIFILM\MPM3\Driver", "OutputPath", XdwOutPutFolder & DwgFileNameWithoutExtension & ".xdw") Then
                'レジストリ書き込みError
                '失敗
                'DocuWorksファイルへの変換に失敗しました()
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0021 & xdwConv.Message)
                MsgBox(clsDefine.ErrMessage.E0021 & vbCrLf & xdwConv.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If
            '印刷変換
            If Not xdwConv.PublishExecute(IniFile.DocuworksPrinter, acDoc.Size, acDoc.ScaleMode, acDoc.Orientation, DwgFileNameWithoutExtension & ".xdw") Then
                '失敗
                'DocuWorksファイルへの変換に失敗しました()
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0021 & xdwConv.Message)
                MsgBox(clsDefine.ErrMessage.E0021 & vbCrLf & xdwConv.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '進捗率 20%
            ProgressBar1.Value = 20

            '--------------------
            'DXF変換
            '--------------------
            clsLog.write("frmProgressBar", "ConvertExecute", "DXF Convert Publish")
            lblMessage.Text = clsDefine.InfoMessage.I0022

            Dim dxfConv As clsDxfConvert = New clsDxfConvert(invApp, acDoc.Document, IniFile.WorkFolder)
            If Not dxfConv.PublishExecute(IniFile.DxfIniFile, DwgFileNameWithoutExtension & ".dxf") Then
                '失敗
                'DXFファイルへの変換に失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0031 & dxfConv.Message)
                MsgBox(clsDefine.ErrMessage.E0031 & vbCrLf & dxfConv.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '進捗率 30%
            ProgressBar1.Value = 30

            '--------------------
            '属性ファイル新規作成
            '--------------------
            Dim csvFileName As String = IniFile.WorkFolder & DwgFileNameWithoutExtension & ".csv"
            Dim csvFile As clsCsvOutput = New clsCsvOutput(csvFileName)
            If Not csvFile.NewFileCreate() Then
                '失敗
                '属性ファイル出力に失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0061 & csvFile.Message)
                MsgBox(clsDefine.ErrMessage.E0061 & vbCrLf & csvFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If
            '図面のiPropertyを属性に設定
            csvFile.P10_SEIZU_SYA = acDoc.P10_SEIZU_SYA
            csvFile.P11_SEIZU_SAKUZUBI = acDoc.P11_SEIZU_SAKUZUBI
            csvFile.P20_SYAKUDO = acDoc.P20_SYAKUDO

            Dim arrModelFiles As New List(Of clsDocument)   'モデルファイル一覧
            Dim arrStepFiles As New List(Of String)         'STEPファイル一覧
            Dim BarCountupValue As Integer = 60 / acDoc.Views.Count
            Dim ProgressCnt As Integer = 0
            For Each modelFileName As String In acDoc.Views

                'モデルファイル名取得(フォルダ無、拡張子無)
                Dim modelFileNameWithoutExtension As String
                modelFileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(modelFileName)

                '--------------------
                'モデルファイルOpen
                '--------------------
                lblMessage.Text = clsDefine.InfoMessage.I0023

                '--------------------
                'ipnはスルー
                '2020/9/7
                '拡張子
                Dim DocExt As String = IO.Path.GetExtension(modelFileName)
                If DocExt.ToUpper().Equals(".IPN") Then
                    clsLog.write("frmProgressBar", "ConvertExecute", "IPN Continue")
                    '進捗率 30% + α
                    ProgressBar1.Value = 30 + (ProgressCnt * BarCountupValue) + BarCountupValue
                    Continue For
                End If
                '2020/9/7
                '--------------------

                Dim flgOpen As Integer = 0  '20160830
                Dim oModel As clsDocument = New clsDocument()
                'If Not oModel.Open(invApp, modelFileName, flgOpen) Then    '20160830
                If Not oModel.Open(invApp, modelFileName, flgOpen) Then
                    '失敗
                    'モデルファイルのOpenに失敗しました
                    clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0041 & "FileName." & modelFileName & " " & oModel.Message)
                    MsgBox(clsDefine.ErrMessage.E0041 & vbCrLf & "FileName." & modelFileName & vbCrLf & oModel.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                    ProgramErrored()
                    Exit Sub
                End If

                '進捗率 30% + α
                ProgressBar1.Value = 30 + (ProgressCnt * BarCountupValue) + (BarCountupValue / 4)

                '--------------------
                'STEP変換
                '--------------------
                clsLog.write("frmProgressBar", "ConvertExecute", "STEP Convert Publish")
                lblMessage.Text = clsDefine.InfoMessage.I0024

                Dim stepConv As clsStepConvert = New clsStepConvert(invApp, oModel.Document, IniFile.WorkFolder)
                If Not stepConv.PublishExecute(IniFile.ApplicationProtocolType, IniFile.Tolerance, modelFileNameWithoutExtension & ".stp") Then
                    '失敗
                    'STEPファイルへの変換に失敗しました
                    clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0050 & stepConv.Message)
                    MsgBox(clsDefine.ErrMessage.E0050 & vbCrLf & stepConv.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                    ProgramErrored()
                    Exit Sub
                End If
                '変換済みSTEPファイル名の確保
                arrStepFiles.Add(stepConv.FileName)

                '進捗率 30% + α
                ProgressBar1.Value = 30 + (ProgressCnt * BarCountupValue) + ((BarCountupValue / 4) * 2)

                '--------------------
                '属性抽出
                '--------------------
                clsLog.write("frmProgressBar", "ConvertExecute", "iProperty Extraction")
                lblMessage.Text = clsDefine.InfoMessage.I0025

                arrModelFiles.Add(oModel)

                '進捗率 30% + α
                ProgressBar1.Value = 30 + (ProgressCnt * BarCountupValue) + ((BarCountupValue / 4) * 3)

                '--------------------
                'モデルファイルClose
                '--------------------
                If oModel.Already = False Then
                    If flgOpen = 0 Then 'Open処理を実施したか? 20160830
                        If Not oModel.Close() Then
                            '失敗
                            'モデルファイルのCloseに失敗しました。
                            clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0042 & "FileName." & modelFileName & " " & oModel.Message)
                            MsgBox(clsDefine.ErrMessage.E0042 & vbCrLf & "FileName." & modelFileName & vbCrLf & oModel.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                            ProgramErrored()
                            Exit Sub
                        End If
                    Else
                        'CloseせずにIDWに戻る
                        acDoc.Active()
                    End If
                End If

                '進捗率 30% + α
                ProgressBar1.Value = 30 + (ProgressCnt * BarCountupValue) + BarCountupValue
                ProgressCnt = ProgressCnt + 1

            Next

            '--------------------
            '属性出力
            '--------------------

            '対象モデル選別
            Dim targetModel As clsDocument = Nothing
            '1)アセンブリが存在する
            For Each oModel As clsDocument In arrModelFiles
                If oModel.DocumentType = Inventor.DocumentTypeEnum.kAssemblyDocumentObject Then
                    targetModel = oModel
                    Exit For
                End If
            Next
            If targetModel Is Nothing Then
                For Each oModel As clsDocument In arrModelFiles
                    If oModel.DocumentType = Inventor.DocumentTypeEnum.kPartDocumentObject Then
                        targetModel = oModel
                        Exit For
                    End If
                Next
            End If
            If targetModel Is Nothing Then
                'モデル無
                'モデルファイルの取得に失敗しました。
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0063)
                MsgBox(clsDefine.ErrMessage.E0063 & vbCrLf & csvFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '対象モデルのiPropertyを属性に設定
            csvFile.P01_MEISHO = targetModel.P01_MEISHO
            csvFile.P02_HINMEI = targetModel.P02_HINMEI
            csvFile.P03_ZUBAN = targetModel.P03_ZUBAN
            csvFile.P04_KAITEI_NO = targetModel.P04_KAITEI_NO
            csvFile.P05_ZAISHITSU = targetModel.P05_ZAISHITSU
            csvFile.P06_DAISU = targetModel.P06_DAISU
            csvFile.P07_HYOMEN_SYORI = targetModel.P07_HYOMEN_SYORI
            csvFile.P08_SEKKEI_SYA = targetModel.P08_SEKKEI_SYA
            csvFile.P09_SEKKEI_SAKUZUBI = targetModel.P09_SEKKEI_SAKUZUBI
            csvFile.P12_BIKO = targetModel.P12_BIKO
            csvFile.P13_MAKER = targetModel.P13_MAKER
            csvFile.P14_JYURYO = targetModel.P14_JYURYO
            csvFile.P15_HYOMENSEKI = targetModel.P15_HYOMENSEKI
            csvFile.P16_BUNRUI_KIGO = targetModel.P16_BUNRUI_KIGO
            csvFile.P17_KATABAN = targetModel.P17_KATABAN
            csvFile.P18_KAITEI_RIYU = targetModel.P18_KAITEI_RIYU
            csvFile.P19_SYUTSUZU_KAKUNIN = targetModel.P19_SYUTSUZU_KAKUNIN

            '04_改定No.の先頭に「-」がないかチェックし、あれば削除する
            If csvFile.P04_KAITEI_NO.Length > 0 Then
                If csvFile.P04_KAITEI_NO.Substring(0, 1) = "-" Then
                    '「-」有
                    If csvFile.P04_KAITEI_NO.Length > 1 Then
                        '2文字以上の場合は先頭の「-」を省く
                        csvFile.P04_KAITEI_NO = csvFile.P04_KAITEI_NO.Substring(1)
                    Else
                        '1文字の場合は空白にする
                        csvFile.P04_KAITEI_NO = ""
                    End If
                End If
            End If

            '04_改定No.必須チェック
            If csvFile.P04_KAITEI_NO = "" Then
                '必須項目エラー
                'iProperty「04_改定No.」の内容が不正です。
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0062 & csvFile.Message)
                MsgBox(clsDefine.ErrMessage.E0062 & vbCrLf & csvFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '属性出力処理
            If Not csvFile.WriteProperty() Then
                '失敗
                '属性ファイル出力に失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0061 & csvFile.Message)
                MsgBox(clsDefine.ErrMessage.E0061 & vbCrLf & csvFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '--------------------
            'ファイル添付
            '--------------------
            clsLog.write("frmProgressBar", "ConvertExecute", "DXF and STEP is attached")
            lblMessage.Text = clsDefine.InfoMessage.I0026

            Dim xdwFile As clsDocuworks = New clsDocuworks(xdwConv.FileName)
            'DXFファイルの添付
            If Not xdwFile.AddFile(dxfConv.FileName) Then
                '失敗
                'DocuWorksファイルへのDXF,STEPファイル添付に失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0070 & dxfConv.FileName & "filename" & " " & xdwFile.Message)
                MsgBox(clsDefine.ErrMessage.E0070 & vbCrLf & "FileName." & dxfConv.FileName & vbCrLf & xdwFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If
            'STEPファイルの添付
            If Not xdwFile.AddFile(arrStepFiles) Then
                '失敗
                'DocuWorksファイルへのDXF,STEPファイル添付に失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0070 & " " & xdwFile.Message)
                MsgBox(clsDefine.ErrMessage.E0070 & vbCrLf & xdwFile.Message, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
                ProgramErrored()
                Exit Sub
            End If

            '進捗率 90%
            ProgressBar1.Value = 90

            '--------------------
            '配置
            '--------------------
            clsLog.write("frmProgressBar", "ConvertExecute", "XDW and CSV is Copy")
            lblMessage.Text = clsDefine.InfoMessage.I0027

            Try
                'Docuwoks配置ファイル名(属性CSVの P04改定No を付加)
                Dim OutDocuworksFileName As String = System.IO.Path.GetFileNameWithoutExtension(xdwConv.FileName) & "-" & csvFile.P04_KAITEI_NO & System.IO.Path.GetExtension(xdwConv.FileName)
                '-- 20160331 配置先ファイル存在チェックはcsvも同様に行う
                Dim OutCsvFileName As String = System.IO.Path.GetFileNameWithoutExtension(OutDocuworksFileName) & ".csv"
                '--

                '配置先にファイル存在チェック
                '-- 20160331 配置先ファイル存在チェックはcsvも同様に行う
                'If System.IO.File.Exists(IniFile.OutputDocuworksFolder & OutDocuworksFileName) Then
                '    '存在する
                '    'Docuwoks配置ファイル名に日時追加
                '    OutDocuworksFileName = System.IO.Path.GetFileNameWithoutExtension(xdwConv.FileName) & "-" & csvFile.P04_KAITEI_NO & "_" & Now().ToString("yyyyMMddHHmmss") & System.IO.Path.GetExtension(xdwConv.FileName)
                'End If
                '属性CSVファイルも同じ名前とする
                'Dim OutCsvFileName As String = System.IO.Path.GetFileNameWithoutExtension(OutDocuworksFileName) & ".csv"
                If System.IO.File.Exists(IniFile.OutputDocuworksFolder & OutDocuworksFileName) Then
                    '存在する
                    'Docuwoks配置ファイル名に日時追加
                    OutDocuworksFileName = System.IO.Path.GetFileNameWithoutExtension(xdwConv.FileName) & "-" & csvFile.P04_KAITEI_NO & "_" & Now().ToString("yyyyMMddHHmmss") & System.IO.Path.GetExtension(xdwConv.FileName)
                    '属性CSVファイルも同じ名前とする
                    OutCsvFileName = System.IO.Path.GetFileNameWithoutExtension(OutDocuworksFileName) & ".csv"
                Else
                    If System.IO.File.Exists(IniFile.OutputCsvFolder & OutCsvFileName) Then
                        '存在する
                        'Docuwoks配置ファイル名に日時追加
                        OutDocuworksFileName = System.IO.Path.GetFileNameWithoutExtension(xdwConv.FileName) & "-" & csvFile.P04_KAITEI_NO & "_" & Now().ToString("yyyyMMddHHmmss") & System.IO.Path.GetExtension(xdwConv.FileName)
                        '属性CSVファイルも同じ名前とする
                        OutCsvFileName = System.IO.Path.GetFileNameWithoutExtension(OutDocuworksFileName) & ".csv"
                    End If
                End If
                '--

                '-- Debug→Infoに変更
                'clsLog.write("frmProgressBar", "ConvertExecute", "Docuworks File Path:" & IniFile.OutputDocuworksFolder & OutDocuworksFileName, clsDefine.LogLevel.Debug)
                'clsLog.write("frmProgressBar", "ConvertExecute", "CSV File Path      :" & IniFile.OutputCsvFolder & OutCsvFileName, clsDefine.LogLevel.Debug)
                clsLog.write("frmProgressBar", "ConvertExecute", "Docuworks File Path:" & IniFile.OutputDocuworksFolder & OutDocuworksFileName)
                clsLog.write("frmProgressBar", "ConvertExecute", "CSV File Path      :" & IniFile.OutputCsvFolder & OutCsvFileName)
                '--

                'xdwファイルコピー
                FileCopy(xdwConv.FileName, IniFile.OutputDocuworksFolder & OutDocuworksFileName)

                '属性CSVファイルコピー
                FileCopy(csvFile.FileName, IniFile.OutputCsvFolder & OutCsvFileName)

            Catch ex As Exception
                '失敗
                '配置先へDocuWorksファイル、属性ファイルのコピーに失敗しました
                clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0081 & ex.Message)
                MsgBox(clsDefine.ErrMessage.E0081 & vbCrLf & ex.Message)
                ProgramErrored()
                Exit Sub
            End Try

            '進捗率 100%
            ProgressBar1.Value = 100
            lblMessage.Text = ""

            '--------------------
            '作業ファイル削除
            '--------------------
            Try
                System.IO.File.Delete(dxfConv.FileName)
                System.IO.File.Delete(xdwConv.FileName)
                System.IO.File.Delete(csvFile.FileName)
                For Each stepFile As String In arrStepFiles
                    System.IO.File.Delete(stepFile)
                Next
            Catch ex As Exception

            End Try

        Else
            '図面(idw)ファイルではありません
            clsLog.write("frmProgressBar", "ConvertExecute", "Error:" & clsDefine.ErrMessage.E0010)
            MsgBox(clsDefine.ErrMessage.E0010 & vbCrLf & "図面(idw)ファイルを選択して再度実行してください。", MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
            ProgramErrored()
            Exit Sub
        End If

        clsLog.write("frmProgressBar", "ConvertExecute", "ConvertExecute Main End")

        '完了
        Me.lblMessage.Text = clsDefine.InfoMessage.I0028
        MsgBox(clsDefine.InfoMessage.I0028, MsgBoxStyle.OkOnly, clsDefine.PROGRAM_NAME)
        Me.Refresh()
        Me.Close()

    End Sub

    ''' <summary>
    ''' 作業フォルダ内のフォルダ削除
    ''' </summary>
    ''' <param name="anWorkFolder"></param>
    ''' <remarks></remarks>
    Private Sub clsWorkFolder(ByVal anWorkFolder As String)

        For Each file As String In System.IO.Directory.GetFiles(anWorkFolder)

            If System.IO.Path.GetExtension(file).ToUpper = ".XDW" Or _
                System.IO.Path.GetExtension(file).ToUpper = ".DXF" Or _
                System.IO.Path.GetExtension(file).ToUpper = ".STP" Or _
                System.IO.Path.GetExtension(file).ToUpper = ".CSV" Then

                Try
                    System.IO.File.Delete(file)
                Catch ex As Exception
                    clsLog.write("frmProgressBar", "clsWorkFolder", "file delete error." & ex.Message)
                End Try

            End If
        Next

    End Sub

    ''' <summary>
    ''' 変換処理開始
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ProgressStart()

        'コントロール初期化
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0

        'メイン処理開始
        Try
            ConvertExecute()
        Catch ex As Exception
            clsLog.write("frmProgressBar", "ProgressStart", "Error:" & ex.Message)
            ProgramErrored()
        End Try

    End Sub

    ''' <summary>
    ''' エラーの為処理終了
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ProgramErrored()

        Me.Refresh()

        Me.Close()

    End Sub

End Class