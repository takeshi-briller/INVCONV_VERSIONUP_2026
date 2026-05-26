'------------------------------------------------------------
' Copyright (c) Autodesk, Inc. All rights reserved 
' Written by Philippe Leefsma 2011 - ADN/Developer Technical Services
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
Imports System.Collections.Generic
Imports System.Runtime.InteropServices

Imports Inventor

Namespace Autodesk.ADN.Utility.Interaction

    '------------------------------------------------------------
    ' A wrapper class to handle Interaction Events
    '
    '------------------------------------------------------------
    Public Class AdnInteractionManager
        '------------------------------------------------------------
        ' Members
        '
        '------------------------------------------------------------
        Private _Application As Inventor.Application

        Private _InteractionEvents As InteractionEvents
        Private _SelectEvents As SelectEvents
        Private _MouseEvents As MouseEvents

        Private _AllowCleanup As Boolean

        Private _SelectedEntities As List(Of System.Object)

        Private _PreSelectFilters As List(Of ObjectTypeEnum)

        '------------------------------------------------------------
        ' Constructor
        '
        '------------------------------------------------------------
        Public Sub New(ByVal Application As Inventor.Application)
            _Application = Application

            _InteractionEvents = Nothing

            _SelectedEntities = New List(Of System.Object)()

            _PreSelectFilters = New List(Of ObjectTypeEnum)()
        End Sub

        Public ReadOnly Property InteractionEvents() As InteractionEvents
            Get
                Return _InteractionEvents
            End Get
        End Property

        Public ReadOnly Property SelectEvents() As SelectEvents
            Get
                Return _SelectEvents
            End Get
        End Property

        Public ReadOnly Property MouseEvents() As MouseEvents
            Get
                Return _MouseEvents
            End Get
        End Property

        '------------------------------------------------------------
        ' Use: Returns list of currently selected entities
        '
        '------------------------------------------------------------
        Public ReadOnly Property SelectedEntities() As List(Of System.Object)
            Get
                Return _SelectedEntities
            End Get
        End Property

        '------------------------------------------------------------
        ' use: Initializes event handlers
        '
        '------------------------------------------------------------
        Public Sub Initialize()
            _InteractionEvents = _Application.CommandManager.CreateInteractionEvents()

            _SelectEvents = _InteractionEvents.SelectEvents
            _MouseEvents = _InteractionEvents.MouseEvents

            _SelectEvents.Enabled = True
            _SelectEvents.SingleSelectEnabled = False

            AddHandler _SelectEvents.OnPreSelect, AddressOf SelectEvents_OnPreSelect

            AddHandler _SelectEvents.OnSelect, AddressOf SelectEvents_OnSelect

            AddHandler _SelectEvents.OnUnSelect, AddressOf SelectEvents_OnUnSelect

            AddHandler _InteractionEvents.OnTerminate, AddressOf InteractionEvents_OnTerminate
        End Sub

        '------------------------------------------------------------
        ' Use: Add selection filter.
        '
        '------------------------------------------------------------
        Public Sub AddSelectionFilter(ByVal filter As SelectionFilterEnum)
            If _SelectEvents IsNot Nothing Then
                _SelectEvents.AddSelectionFilter(filter)
            End If
        End Sub

        '------------------------------------------------------------
        ' Use: Add pre-selection filter.
        '
        '------------------------------------------------------------
        Public Sub AddPreSelectionFilter(ByVal preSelectFilter As ObjectTypeEnum)
            _PreSelectFilters.Add(preSelectFilter)
        End Sub

        '------------------------------------------------------------
        ' Use: Clear all selection filters
        '
        '------------------------------------------------------------
        Public Sub ClearSelectionFilters()
            _PreSelectFilters.Clear()

            If _SelectEvents IsNot Nothing Then
                _SelectEvents.ClearSelectionFilter()
            End If
        End Sub

        '------------------------------------------------------------
        ' Use: Starts selection.
        '
        '------------------------------------------------------------
        Public Sub Start(ByVal statusbartxt As String)

            _SelectedEntities.Clear()

            _InteractionEvents.StatusBarText = statusbartxt

            _InteractionEvents.Start()

            _AllowCleanup = True

        End Sub

        Public Sub [Stop]()

            _AllowCleanup = False

            _InteractionEvents.[Stop]()

        End Sub

        '------------------------------------------------------------
        ' Use: OnPreSelect Handler.
        '
        '------------------------------------------------------------
        Private Sub SelectEvents_OnPreSelect( _
            ByRef PreSelectEntity As Object, _
            ByRef DoHighlight As Boolean, _
            ByRef MorePreSelectEntities As ObjectCollection, _
            ByVal SelectionDevice As SelectionDeviceEnum, _
            ByVal ModelPosition As Point, _
            ByVal ViewPosition As Point2d, _
            ByVal View As View)

            If _PreSelectFilters.Count <> 0 AndAlso Not _PreSelectFilters.Contains(AdnInteractionManager.GetInventorType(PreSelectEntity)) Then
                DoHighlight = False
                Return
            End If

            DoHighlight = True

        End Sub

        '------------------------------------------------------------
        ' Use: OnSelect Handler.
        '
        '------------------------------------------------------------
        Private Sub SelectEvents_OnSelect( _
            ByVal JustSelectedEntities As ObjectsEnumerator, _
            ByVal SelectionDevice As SelectionDeviceEnum, _
            ByVal ModelPosition As Point, _
            ByVal ViewPosition As Point2d, _
            ByVal View As View)

            If JustSelectedEntities.Count <> 0 Then
                Dim selectedObj As System.Object = JustSelectedEntities(1)

                _SelectedEntities.Add(selectedObj)
            End If

        End Sub

        '------------------------------------------------------------
        ' Use: OnUnSelect Handler.
        '
        '------------------------------------------------------------
        Private Sub SelectEvents_OnUnSelect( _
            ByVal UnSelectedEntities As ObjectsEnumerator, _
            ByVal SelectionDevice As SelectionDeviceEnum, _
            ByVal ModelPosition As Point, _
            ByVal ViewPosition As Point2d, _
            ByVal View As View)

            For Each unselectedObj As System.Object In UnSelectedEntities
                If _SelectedEntities.Contains(unselectedObj) Then
                    _SelectedEntities.Remove(unselectedObj)
                End If

            Next
        End Sub

        '------------------------------------------------------------
        ' Use: Performs interaction cleanup.
        '
        '------------------------------------------------------------
        Private Sub CleanUp()

            If _InteractionEvents IsNot Nothing Then
                _SelectedEntities.Clear()

                _PreSelectFilters.Clear()

                RemoveHandler _SelectEvents.OnPreSelect, AddressOf SelectEvents_OnPreSelect

                RemoveHandler _SelectEvents.OnSelect, AddressOf SelectEvents_OnSelect

                RemoveHandler _SelectEvents.OnUnSelect, AddressOf SelectEvents_OnUnSelect

                RemoveHandler _InteractionEvents.OnTerminate, AddressOf InteractionEvents_OnTerminate

                Marshal.ReleaseComObject(_SelectEvents)
                _SelectEvents = Nothing

                Marshal.ReleaseComObject(_InteractionEvents)
                _InteractionEvents = Nothing
            End If

        End Sub

        '------------------------------------------------------------
        ' Use: Terminates Interaction event.
        '
        '------------------------------------------------------------
        Public Sub Terminate()
            If _InteractionEvents IsNot Nothing Then
                _AllowCleanup = True

                _InteractionEvents.[Stop]()
            End If
        End Sub

        '------------------------------------------------------------
        ' Use: OnTerminate handler.
        '
        '------------------------------------------------------------
        Private Sub InteractionEvents_OnTerminate()
            If _AllowCleanup Then
                CleanUp()

                OnTerminate(New OnTerminateEventArgs())
            End If
        End Sub

        '------------------------------------------------------------
        ' Use: Exposes OnTerminate Event for InteractionManager.
        '
        '------------------------------------------------------------
        Public Class OnTerminateEventArgs
            Inherits EventArgs

            Public Sub New()
            End Sub
        End Class

        Private Sub OnTerminate(ByVal e As OnTerminateEventArgs)
            RaiseEvent OnTerminateEvent(Me, e)
        End Sub

        Public Delegate Sub OnTerminateHandler(ByVal o As Object, ByVal e As OnTerminateEventArgs)

        Public Event OnTerminateEvent As OnTerminateHandler

        '------------------------------------------------------------
        ' Use: Late-binded method to retrieve ObjectType property
        '
        '------------------------------------------------------------
        Private Shared Function GetInventorType(ByVal obj As [Object]) As ObjectTypeEnum

            Try

                Dim objType As System.Object = _
                    obj.[GetType]().InvokeMember( _
                        "Type", _
                        System.Reflection.BindingFlags.GetProperty, _
                        Nothing, _
                        obj, _
                        Nothing, _
                        Nothing, _
                        Nothing, _
                        Nothing)

                Return DirectCast(objType, ObjectTypeEnum)

            Catch
                'error...
                Return ObjectTypeEnum.kGenericObject
            End Try

        End Function

    End Class

End Namespace
