Imports System

Imports Inventor
Imports INVCONV.Autodesk.ADN.Utility.CommandUtils

'////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
'// CadConvertCommand Inventor Add-in Command
'//  
'// Author: Yamashita
'// Creation date: 2015/12/15 16:19:23
'// 
'////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
Namespace INVCONV 

    Class CadConvertCommand
        Inherits AdnButtonCommandBase

        ' Inventor Application Object
        Private invApp As Inventor.Application

        Private _userInputEvents As UserInputEvents

        Public Sub New(ByVal Application As Inventor.Application)
            MyBase.New(Application)

            invApp = Application

            _userInputEvents = Application.CommandManager.UserInputEvents

            ' Uncomment for context menu support (Inventor 2012 and higher)
            'AddHandler _userInputEvents.OnLinearMarkingMenu, _
            '    AddressOf Me.OnLinearMarkingMenu

            'AddHandler _userInputEvents.OnRadialMarkingMenu, _
            '    AddressOf Me.OnRadialMarkingMenu

        End Sub

        Public Overrides ReadOnly Property DisplayName() As String
            Get
                Return "変換実行"
            End Get
        End Property

        Public Overrides ReadOnly Property InternalName() As String
            Get
                Return "SWS.INVCONV.CadConvertCommand"
            End Get
        End Property

        Public Overrides ReadOnly Property Classification() As CommandTypesEnum
            Get
                Return CommandTypesEnum.kEditMaskCmdType
            End Get
        End Property

        Public Overrides ReadOnly Property ClientId() As String
            Get
                Dim t As Type = GetType(StandardAddInServer)
                Return t.GUID.ToString("B")
            End Get
        End Property

        Public Overrides ReadOnly Property Description() As String
            Get
                Return "CADデータ変換"
            End Get
        End Property

        Public Overrides ReadOnly Property ToolTipText() As String
            Get
                Return "CADデータ変換を実行します"
            End Get
        End Property

        Public Overrides ReadOnly Property ButtonDisplay() As ButtonDisplayEnum
            Get
                Return ButtonDisplayEnum.kDisplayTextInLearningMode
            End Get
        End Property

        Public Overrides ReadOnly Property IconName() As String
            Get
                Return "INVCONV.DwCadConvert.ico" 'Return String.Empty
            End Get
        End Property


        Protected Overrides Sub OnExecute(ByVal context As NameValueMap)

            clsLog.write("CadConvertCommand", "OnExecute", "----------------", clsDefine.LogLevel.Debug)
            clsLog.write("CadConvertCommand", "OnExecute", "Begin", clsDefine.LogLevel.Debug)

            '処理開始
            If MsgBox(clsDefine.InfoMessage.I0010, MsgBoxStyle.YesNo, clsDefine.PROGRAM_NAME) = MsgBoxResult.Yes Then

                clsLog.write("CadConvertCommand", "OnExecute", "frmProgressBar ShowDialog")
                '--------------------
                '進捗バー
                '--------------------
                Dim fProgressBar As frmProgressBar = New frmProgressBar()
                fProgressBar.invApp = invApp
                fProgressBar.ProgressBar1.Maximum = 100
                fProgressBar.ProgressBar1.Minimum = 0
                fProgressBar.ProgressBar1.Value = 0

                '画面更新OFF
                invApp.ScreenUpdating = False
                ' 処理開始
                Try
                    fProgressBar.ShowDialog()
                Catch ex As Exception
                    'Exception
                    clsLog.write("CadConvertCommand", "OnExecute", "Error:" & ex.Message)
                End Try

                '画面更新ON
                invApp.ScreenUpdating = True
            End If

            'RegisterCommandForm(new MyFormCmd(), false)

            ' Start Interaction
            'InteractionManager.Start("Select Entity: ")

            ' Call Terminate here if you do not display a form 
            ' with RegisterCommandForm method in your command
            Terminate()

            clsLog.write("CadConvertCommand", "OnExecute", "Finish", clsDefine.LogLevel.Debug)

        End Sub

        Protected Overrides Sub OnHelp(ByVal context As NameValueMap)

        End Sub

        ' Uncomment for context menu support (Inventor 2012 and higher)
        'Protected Sub OnLinearMarkingMenu( _
        '    ByVal SelectedEntities As ObjectsEnumerator, _
        '    ByVal SelectionDevice As SelectionDeviceEnum, _
        '    ByVal LinearMenu As CommandControls, _
        '    ByVal AdditionalInfo As NameValueMap)

        '    ' Add this button to linear context menu
        '    'LinearMenu.AddButton(_controlDef, true, true, "", false)

        'End Sub

        'Protected Sub OnRadialMarkingMenu( _
        '    ByVal SelectedEntities As ObjectsEnumerator, _
        '    ByVal SelectionDevice As SelectionDeviceEnum, _
        '    ByVal RadialMenu As RadialMarkingMenu, _
        '    ByVal AdditionalInfo As NameValueMap)

        '    ' Add this button to radial context menu
        '    'RadialMenu.NorthControl = _controlDef

        'End Sub

    End Class

End Namespace
