''' <summary>
''' 
''' CSV OutPut
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsCsvOutput

    Property Message As String                  'Exception Message
    Property FileName As String                 '属性ファイル名

    '属性(iPeropert値)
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

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <param name="anCsvFileName">属性CSVファイル名</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal anCsvFileName As String)

        FileName = anCsvFileName
        Message = ""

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
    ''' 属性ファイル新規作成
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NewFileCreate() As Boolean

        NewFileCreate = False

        Try
            '新規ファイル作成
            Using writer As System.IO.StreamWriter = New System.IO.StreamWriter(FileName, False, System.Text.Encoding.UTF8)
                '
            End Using
        Catch ex As Exception
            Message = ex.Message
            Exit Function
        End Try

        NewFileCreate = True

    End Function

    ''' <summary>
    ''' 属性ファイルに書き込み
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteProperty() As Boolean

        WriteProperty = False

        '--20160318 ログ追加
        clsLog.write("clsCsvOutput", "WriteProperty", "Start", clsDefine.LogLevel.Debug)
        '--

        Try
            '新規ファイル作成
            Using writer As System.IO.StreamWriter = New System.IO.StreamWriter(FileName, True, System.Text.Encoding.UTF8)
                Dim sStr As String = ""

                '--20160318 ログ追加
                clsLog.write("clsCsvOutput", "WriteProperty", "01:" & P01_MEISHO, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "02:" & P02_HINMEI, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "03:" & P03_ZUBAN, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "04:" & P04_KAITEI_NO, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "05:" & P05_ZAISHITSU, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "06:" & P06_DAISU, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "07:" & P07_HYOMEN_SYORI, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "08:" & P08_SEKKEI_SYA, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "09:" & P09_SEKKEI_SAKUZUBI, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "10:" & P10_SEIZU_SYA, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "11:" & P11_SEIZU_SAKUZUBI, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "12:" & P12_BIKO, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "13:" & P13_MAKER, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "14:" & P14_JYURYO, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "15:" & P15_HYOMENSEKI, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "16:" & P16_BUNRUI_KIGO, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "17:" & P17_KATABAN, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "18:" & P18_KAITEI_RIYU, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "19:" & P19_SYUTSUZU_KAKUNIN, clsDefine.LogLevel.Debug)
                clsLog.write("clsCsvOutput", "WriteProperty", "20:" & P20_SYAKUDO, clsDefine.LogLevel.Debug)
                '--

                'ヘッダー
                sStr = ""
                sStr = """" & clsDefine.CsvHeaderName.P01 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P02 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P03 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P04 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P05 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P06 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P07 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P08 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P09 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P10 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P11 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P12 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P13 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P14 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P15 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P16 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P17 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P18 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P19 & ""","
                sStr += """" & clsDefine.CsvHeaderName.P20 & """"

                writer.WriteLine(sStr)

                '属性
                sStr = ""
                sStr = """" & P01_MEISHO & ""","
                sStr += """" & P02_HINMEI & ""","
                sStr += """" & P03_ZUBAN & ""","
                sStr += """" & P04_KAITEI_NO & ""","
                sStr += """" & P05_ZAISHITSU & ""","
                sStr += """" & P06_DAISU & ""","
                sStr += """" & P07_HYOMEN_SYORI & ""","
                sStr += """" & P08_SEKKEI_SYA & ""","
                sStr += """" & P09_SEKKEI_SAKUZUBI & ""","
                sStr += """" & P10_SEIZU_SYA & ""","
                sStr += """" & P11_SEIZU_SAKUZUBI & ""","
                sStr += """" & P12_BIKO & ""","
                sStr += """" & P13_MAKER & ""","
                sStr += """" & P14_JYURYO & ""","
                sStr += """" & P15_HYOMENSEKI & ""","
                sStr += """" & P16_BUNRUI_KIGO & ""","
                sStr += """" & P17_KATABAN & ""","
                sStr += """" & P18_KAITEI_RIYU & ""","
                sStr += """" & P19_SYUTSUZU_KAKUNIN & ""","
                sStr += """" & P20_SYAKUDO & """"

                writer.WriteLine(sStr)

                '--20160318 ログ追加
                clsLog.write("clsCsvOutput", "WriteProperty", "completion", clsDefine.LogLevel.Debug)
                '--

            End Using
        Catch ex As Exception

            clsLog.write("clsCsvOutput", "WriteProperty", "Error:" & ex.Message)
            Message = ex.Message
            Exit Function
        End Try

        WriteProperty = True

    End Function

End Class
