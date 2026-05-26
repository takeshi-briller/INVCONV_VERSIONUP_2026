'------------------------------------------------------------
' Copyright (c) Autodesk, Inc. All rights reserved 
' Written by Jan Liska & Philippe Leefsma 2011 - ADN/Developer Technical Services
'
' Permission to use, copy, modify, and distribute this software in
' object code form for any purpose and without fee is hereby granted, 
' provided that the above copyright notice appears in all copies and 
' that both that copyright notice and the limited warranty and
' restricted rights notice below appear in all supporting 
' documentation.
'
' AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
' AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
' MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC. 
' DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
' UNINTERRUPTED OR ERROR FREE.
'------------------------------------------------------------
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms

Imports Inventor
Imports INVCONV.Autodesk.ADN.Utility.WinUtils
Imports INVCONV.Autodesk.ADN.Utility.Interaction

Namespace Autodesk.ADN.Utility.CommandUtils

    Public MustInherit Class AdnButtonCommandBase
        Inherits AdnCommand

        Protected _standardIcon As Icon = Nothing
        Protected _largeIcon As Icon = Nothing

        Protected _controlDef As ButtonDefinition

        Private _bIsRunning As Boolean
        Private _bNotifyExecWhenRunning As Boolean

        Public Property CommandForm() As Form
            Get
                Return m_CommandForm
            End Get
            Friend Set(ByVal value As Form)
                m_CommandForm = value
            End Set
        End Property
        Private m_CommandForm As Form

        Public Property DisplayFormModal() As Boolean
            Get
                Return m_DisplayFormModal
            End Get
            Friend Set(ByVal value As Boolean)
                m_DisplayFormModal = value
            End Set
        End Property
        Private m_DisplayFormModal As Boolean

        Public Property InteractionManager() As AdnInteractionManager
            Get
                Return m_InteractionManager
            End Get
            Friend Set(ByVal value As AdnInteractionManager)
                m_InteractionManager = value
            End Set
        End Property

        Private m_InteractionManager As AdnInteractionManager

        Protected Sub New(ByVal Application As Inventor.Application)
            MyBase.New(Application)

            _bIsRunning = False

            _bNotifyExecWhenRunning = False

            CommandForm = Nothing

            InteractionManager = New AdnInteractionManager(Application)

            AddHandler InteractionManager.OnTerminateEvent, AddressOf Handle_OnTerminateEvent

        End Sub

        Protected Overrides Sub CreateControl()

            Dim commandMgr As CommandManager = Application.CommandManager

            'Create IPictureDisp from Icon resources
            Dim standardIconPict As stdole.IPictureDisp = (If(StandardIcon IsNot Nothing, PictureDispConverter.ToIPictureDisp(StandardIcon), Nothing))

            Dim largeIconPict As stdole.IPictureDisp = (If(LargeIcon IsNot Nothing, PictureDispConverter.ToIPictureDisp(LargeIcon), Nothing))

            _controlDef = commandMgr.ControlDefinitions.AddButtonDefinition(DisplayName, InternalName, Classification, ClientId, Description, ToolTipText, _
             standardIconPict, largeIconPict, ButtonDisplay)

            ControlDefinition = TryCast(_controlDef, ControlDefinition)

            AddHandler _controlDef.OnExecute, AddressOf Handle_ButtonDefinition_OnExecute

            AddHandler _controlDef.OnHelp, AddressOf Handle_ButtonDefinition_OnHelp

        End Sub

#Region "IconMembers"

        Public Overridable ReadOnly Property IconName() As String
            Get
                Return String.Empty
            End Get
        End Property

        Protected ReadOnly Property StandardIcon() As Icon
            Get
                Try
                    If (_standardIcon Is Nothing) AndAlso (String.IsNullOrEmpty(IconName) = False) Then
                        _standardIcon = GetIcon(IconName, New Size(16, 16))
                    End If
                    Return _standardIcon
                Catch
                    Return Nothing
                End Try
            End Get
        End Property

        Protected ReadOnly Property LargeIcon() As Icon
            Get
                Try
                    If (_largeIcon Is Nothing) AndAlso (String.IsNullOrEmpty(IconName) = False) Then
                        _largeIcon = GetIcon(IconName, New Size(32, 32))
                    End If
                    Return _largeIcon
                Catch
                    Return Nothing
                End Try
            End Get
        End Property

        Private Function GetIcon(ByVal name As String, ByVal size As Size) As Icon
            Dim resourceStream As Stream = ResAssembly.GetManifestResourceStream(name)
            Return New Icon(resourceStream, size)
        End Function

#End Region

#Region "FormMembers"

        Protected Sub RegisterCommandForm(ByVal form As Form, ByVal modal As Boolean)
            CommandForm = form

            DisplayFormModal = modal

            CommandForm.KeyPreview = True

            AddHandler CommandForm.FormClosed, New FormClosedEventHandler(AddressOf CommandMainForm_FormClosed)

            AddHandler CommandForm.KeyDown, New KeyEventHandler(AddressOf CommandMainForm_KeyDown)
        End Sub

        Private Sub DisplayForm()
            If CommandForm IsNot Nothing Then
                If CommandForm.Visible Then
                    CommandForm.Focus()
                Else
                    If DisplayFormModal Then
                        CommandForm.ShowDialog(New WindowWrapper(CType(Application.MainFrameHWND, IntPtr)))
                    Else
                        CommandForm.Show(New WindowWrapper(CType(Application.MainFrameHWND, IntPtr)))
                    End If
                End If
            End If
        End Sub

        Private Sub CommandMainForm_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
            If _bIsRunning Then
                Terminate()
            End If
        End Sub

        Private Sub CommandMainForm_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
            If e.KeyCode = Keys.Escape Then
                CommandForm.Close()
            End If
        End Sub

#End Region

        Protected Overridable Sub Terminate()
            _bIsRunning = False
            _controlDef.Pressed = False

            If CommandForm IsNot Nothing Then
                CommandForm.Close()
            End If

            CommandForm = Nothing

            InteractionManager.Terminate()
        End Sub

        Private Sub Handle_OnTerminateEvent(ByVal o As Object, ByVal e As AdnInteractionManager.OnTerminateEventArgs)
            Terminate()
        End Sub

        Protected MustOverride Sub OnExecute(ByVal context As NameValueMap)
        Protected MustOverride Sub OnHelp(ByVal context As NameValueMap)

        Private Sub Handle_ButtonDefinition_OnExecute(ByVal context As NameValueMap)
            Try
                If Not _bIsRunning Then
                    _bIsRunning = True
                    _controlDef.Pressed = True

                    If Not Autodesk.ADN.Utility.InventorUtils.AdnInventorUtilities.InvApplication.ActiveDocument Is Nothing Then
                        InteractionManager.Initialize()
                    End If

                    OnExecute(context)
                ElseIf _bNotifyExecWhenRunning Then
                    OnExecute(context)
                End If

                DisplayForm()
            Catch
                Terminate()
            End Try
        End Sub

        Private Sub Handle_ButtonDefinition_OnHelp(ByVal context As NameValueMap, ByRef handlingCode As HandlingCodeEnum)
            handlingCode = HandlingCodeEnum.kEventHandled

            Try
                OnHelp(context)
            Catch
            End Try
        End Sub

       
    End Class
End Namespace