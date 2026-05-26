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
Imports System.Reflection

Imports Inventor
Imports INVCONV.Autodesk.ADN.Utility.Interaction

Namespace Autodesk.ADN.Utility.CommandUtils
    Public MustInherit Class AdnCommand
        Private _userInputEvents As UserInputEvents

        ' Static method to add new command, needs to be called
        ' in add-in Activate typically
        Public Shared Sub AddCommand(ByVal command As AdnCommand)
            command.ResAssembly = Assembly.GetExecutingAssembly()

            command.CreateControl()
        End Sub

        Public Shared Sub AddCommand(ByVal command As AdnCommand, ByVal resAssembly As Assembly)
            command.ResAssembly = resAssembly

            command.CreateControl()
        End Sub

        Protected MustOverride Sub CreateControl()

        Protected Sub New(ByVal Application As Inventor.Application)
            Me.Application = Application

            _userInputEvents = Application.CommandManager.UserInputEvents

        End Sub

        Protected Property ResAssembly() As Assembly
            Get
                Return m_ResAssembly
            End Get
            Set(ByVal value As Assembly)
                m_ResAssembly = Value
            End Set
        End Property
        Private m_ResAssembly As Assembly

        Public Property ControlDefinition() As ControlDefinition
            Get
                Return m_ControlDefinition
            End Get
            Friend Set(ByVal value As ControlDefinition)
                m_ControlDefinition = Value
            End Set
        End Property
        Private m_ControlDefinition As ControlDefinition

        Public Property Application() As Application
            Get
                Return m_Application
            End Get
            Friend Set(ByVal value As Application)
                m_Application = Value
            End Set
        End Property
        Private m_Application As Application

        Public MustOverride ReadOnly Property DisplayName() As String

        Public MustOverride ReadOnly Property InternalName() As String

        Public MustOverride ReadOnly Property Classification() As CommandTypesEnum

        Public MustOverride ReadOnly Property ClientId() As String

        Public MustOverride ReadOnly Property Description() As String

        Public MustOverride ReadOnly Property ToolTipText() As String

        Public MustOverride ReadOnly Property ButtonDisplay() As ButtonDisplayEnum

        Public Sub Remove()
            OnRemove()

            If ControlDefinition IsNot Nothing Then
                ControlDefinition.Delete()
            End If
        End Sub

        Protected Overridable Sub OnRemove()

        End Sub

    End Class
End Namespace
