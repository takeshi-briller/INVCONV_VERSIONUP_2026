Imports FujiFilm.FB.DocuWorks.Toolkit
Imports System.Collections.Generic

''' <summary>
''' 
''' DocuWorksファイル
''' 
''' </summary>
''' <remarks></remarks>
Public Class clsDocuworks

    Property XdwFileName As String              '対象のDocuworksファイル名(フルパス)
    Property Counter As String                  '添付ファイル数カウンター
    Property Message As String                  'Exception Messag

    ''' <summary>
    ''' New
    ''' </summary>
    ''' <param name="anXdwFile"></param>
    ''' <remarks></remarks>
    Public Sub New(ByVal anXdwFile As String)

        XdwFileName = anXdwFile
        Counter = 0
        Message = ""

    End Sub

    ''' <summary>
    ''' DocuWorksファイルへオリジナルファイを添付
    ''' </summary>
    ''' <param name="anOriginalDataFile"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AddFile(ByVal anOriginalDataFile As String) As Boolean

        AddFile = False

        Try
            Dim XdwHandle As Xdwapi.XDW_DOCUMENT_HANDLE = New Xdwapi.XDW_DOCUMENT_HANDLE()
            Dim XdwMode As Xdwapi.XDW_OPEN_MODE_EX = New Xdwapi.XDW_OPEN_MODE_EX()

            XdwMode.Option = Xdwapi.XDW_OPEN_UPDATE
            XdwMode.AuthMode = Xdwapi.XDW_AUTH_NODIALOGUE

            Dim retapi As Integer = 0

            'DocuworksファイルOpen
            retapi = Xdwapi.XDW_OpenDocumentHandle(XdwFileName, XdwHandle, XdwMode)
            If retapi < 0 Then
                'Error
                Message = "XDW_OpenDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                Exit Function
            End If

            'ファイル添付
            retapi = Xdwapi.XDW_InsertOriginalData(XdwHandle, Counter + 1, anOriginalDataFile)
            If retapi < 0 Then
                'Error
                Message = "XDW_InsertOriginalData Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()

                'DocuworksファイルClose
                retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
                If retapi < 0 Then
                    'Error
                    Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                    Exit Function
                End If

                Exit Function
            End If
            Counter = Counter + 1

            'Docuworksファイル保存
            retapi = Xdwapi.XDW_SaveDocument(XdwHandle)
            If retapi < 0 Then
                'Error
                Message = "XDW_SaveDocument Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()

                'DocuworksファイルClose
                retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
                If retapi < 0 Then
                    'Error
                    Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                    Exit Function
                End If

                Exit Function
            End If

            'DocuworksファイルClose
            retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
            If retapi < 0 Then
                'Error
                Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                Exit Function
            End If
        Catch ex As Exception
            Message = ex.Message
            Exit Function
        End Try

        AddFile = True

    End Function

    ''' <summary>
    ''' DocuWorksファイルへオリジナルファイを添付
    ''' (複数ファイル一括)
    ''' </summary>
    ''' <param name="anOriginalDataFiles"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AddFile(ByVal anOriginalDataFiles As List(Of String)) As Boolean

        AddFile = False

        Try
            Dim XdwHandle As Xdwapi.XDW_DOCUMENT_HANDLE = New Xdwapi.XDW_DOCUMENT_HANDLE()
            Dim XdwMode As Xdwapi.XDW_OPEN_MODE_EX = New Xdwapi.XDW_OPEN_MODE_EX()

            XdwMode.Option = Xdwapi.XDW_OPEN_UPDATE
            XdwMode.AuthMode = Xdwapi.XDW_AUTH_NODIALOGUE

            Dim retapi As Integer = 0

            'DocuworksファイルOpen
            retapi = Xdwapi.XDW_OpenDocumentHandle(XdwFileName, XdwHandle, XdwMode)
            If retapi < 0 Then
                'Error
                Message = "XDW_OpenDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                Exit Function
            End If

            For Each sFile As String In anOriginalDataFiles
                'ファイル添付
                retapi = Xdwapi.XDW_InsertOriginalData(XdwHandle, Counter + 1, sFile)
                If retapi < 0 Then
                    'Error
                    Message = "XDW_InsertOriginalData Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()

                    'DocuworksファイルClose
                    retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
                    If retapi < 0 Then
                        'Error
                        Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                        Exit Function
                    End If

                    Exit Function
                End If
                Counter = Counter + 1
            Next

            'Docuworksファイル保存
            retapi = Xdwapi.XDW_SaveDocument(XdwHandle)
            If retapi < 0 Then
                'Error
                Message = "XDW_SaveDocument Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()

                'DocuworksファイルClose
                retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
                If retapi < 0 Then
                    'Error
                    Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                    Exit Function
                End If

                Exit Function
            End If

            'DocuworksファイルClose
            retapi = Xdwapi.XDW_CloseDocumentHandle(XdwHandle)
            If retapi < 0 Then
                'Error
                Message = "XDW_CloseDocumentHandle Error " & GetErrorID(retapi) & " Code:" & retapi.ToString()
                Exit Function
            End If
        Catch ex As Exception
            Message = ex.Message
            Exit Function
        End Try

        AddFile = True

    End Function

    Public Function GetOriginalDataList() As List(Of String)

        Dim arr As New List(Of String)

        GetOriginalDataList = arr

    End Function

    Private Function GetErrorID(ByVal ErrCode As Integer) As String

        GetErrorID = ""

        Select Case ErrCode
            Case Xdwapi.XDW_E_ACCESSDENIED
                GetErrorID = "XDW_E_ACCESSDENIED"
            Case Xdwapi.XDW_E_APPLICATION_FAILED
                GetErrorID = "XDW_E_APPLICATION_FAILED"
            Case Xdwapi.XDW_E_BAD_FORMAT
                GetErrorID = "XDW_E_BAD_FORMAT"
            Case Xdwapi.XDW_E_BAD_NETPATH
                GetErrorID = "XDW_E_BAD_NETPATH"
            Case Xdwapi.XDW_E_CANCELED
                GetErrorID = "XDW_E_CANCELED"
            Case Xdwapi.XDW_E_DISK_FULL
                GetErrorID = "XDW_E_DISK_FULL"
            Case Xdwapi.XDW_E_FILE_EXISTS
                GetErrorID = "XDW_E_FILE_EXISTS"
            Case Xdwapi.XDW_E_FILE_NOT_FOUND
                GetErrorID = "XDW_E_FILE_NOT_FOUND"
            Case Xdwapi.XDW_E_INFO_NOT_FOUND
                GetErrorID = "XDW_E_INFO_NOT_FOUND"
            Case Xdwapi.XDW_E_INSUFFICIENT_BUFFER
                GetErrorID = "XDW_E_INSUFFICIENT_BUFFER"
            Case Xdwapi.XDW_E_INVALID_ACCESS
                GetErrorID = "XDW_E_INVALID_ACCESS"
            Case Xdwapi.XDW_E_INVALID_NAME
                GetErrorID = "XDW_E_INVALID_NAME"
            Case Xdwapi.XDW_E_INVALID_OPERATION
                GetErrorID = "XDW_E_INVALID_OPERATION"
            Case Xdwapi.XDW_E_INVALIDARG
                GetErrorID = "XDW_E_INVALIDARG"
            Case Xdwapi.XDW_E_NEWFORMAT
                GetErrorID = "XDW_E_NEWFORMAT"
            Case Xdwapi.XDW_E_NOT_INSTALLED
                GetErrorID = "XDW_E_NOT_INSTALLED"
            Case Xdwapi.XDW_E_OUTOFMEMORY
                GetErrorID = "XDW_E_OUTOFMEMORY"
            Case Xdwapi.XDW_E_PROTECT_MODULE
                GetErrorID = "XDW_E_PROTECT_MODULE"
            Case Xdwapi.XDW_E_SHARING_VIOLATION
                GetErrorID = "XDW_E_SHARING_VIOLATION"
            Case Xdwapi.XDW_E_SIGNATURE_MODULE
                GetErrorID = "XDW_E_SIGNATURE_MODULE"
            Case Xdwapi.XDW_E_UNEXPECTED
                GetErrorID = "XDW_E_UNEXPECTED"
            Case Xdwapi.XDW_E_WRITE_FAULT
                GetErrorID = "XDW_E_WRITE_FAULT"
            Case Else
                GetErrorID = ""
        End Select

    End Function

End Class
