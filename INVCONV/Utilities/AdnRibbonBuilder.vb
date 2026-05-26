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
Imports System.Globalization
Imports System.ComponentModel
Imports System.IO
Imports System.Linq
Imports System.Xml
Imports Inventor


Namespace Autodesk.ADN.Utility.RibbonUtils

    Public Class AdnRibbonBuilder

        Private _Application As Inventor.Application
        Private _addinGuid As String

        ' Create Ribbon items based on a Stream generated from an XML description file 
        Public Shared Sub CreateRibbon(ByVal app As Inventor.Application, ByVal addinType As Type, ByVal stream As Stream)

            Dim ribbonBuilder = New AdnRibbonBuilder(app, addinType.GUID.ToString("B"))
            ribbonBuilder.DoCreateRibbon(stream)

        End Sub

        ' Create Ribbon items based on a Stream name, typically an embedded resource xml file
        Public Shared Sub CreateRibbon(ByVal app As Inventor.Application, ByVal addinType As Type, ByVal resourcename As String)

            Dim xmlres As System.IO.Stream = addinType.Assembly.GetManifestResourceStream(resourcename)

            Dim ribbonBuilder = New AdnRibbonBuilder(app, addinType.GUID.ToString("B"))
            ribbonBuilder.DoCreateRibbon(xmlres)

        End Sub

        ' Create Ribbon items based on an existing xml file on the disk
        Public Shared Sub CreateRibbonFromFile(ByVal app As Inventor.Application, ByVal addinType As Type, ByVal xmlfile As String)

            Dim ribbonBuilder = New AdnRibbonBuilder(app, addinType.GUID.ToString("B"))
            ribbonBuilder.DoCreateRibbon(xmlfile)

        End Sub

        Private Sub New(ByVal Application As Inventor.Application, ByVal guid As String)
            _Application = Application
            _addinGuid = guid
        End Sub

        Private Sub DoCreateRibbon(ByVal stream As Stream)
            Dim xdoc As New XmlDocument()
            xdoc.Load(stream)
            ProcessDocument(xdoc)
        End Sub

        Private Sub DoCreateRibbon(ByVal fileName As String)
            Dim xdoc As New XmlDocument()
            xdoc.Load(fileName)
            ProcessDocument(xdoc)
        End Sub

        Private Sub ProcessDocument(ByVal xdoc As XmlDocument)
            Dim tabNodes As XmlNodeList = xdoc.SelectNodes("//RibbonTab")

            For Each tabNode As XmlNode In tabNodes
                ProcessTabNode(tabNode)
            Next
        End Sub

        Private Sub ProcessTabNode(ByVal node As XmlNode)
            Dim uiManager As UserInterfaceManager = _Application.UserInterfaceManager

            Dim ribbonNames As String() = node.Attributes("ribbons").Value.Split("|"c)
            Dim displayName As String = XmlUtilities.GetAttributeValue(Of String)(node, "displayName")
            Dim internalName As String = node.Attributes("internalName").Value
            Dim targetTab As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetTab")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim contextual As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "contextual")

            For Each ribbon As Ribbon In uiManager.Ribbons
                If ribbonNames.Contains(ribbon.InternalName) = False Then
                    Continue For
                End If

                Dim tab As RibbonTab = ribbon.RibbonTabs.OfType(Of RibbonTab)().SingleOrDefault(Function(t) t.InternalName = internalName)

                If tab Is Nothing Then
                    tab = ribbon.RibbonTabs.Add(displayName, internalName, _addinGuid, If(String.IsNullOrEmpty(targetTab), String.Empty, targetTab), If(insertBefore.HasValue, insertBefore.Value, False), If(contextual.HasValue, contextual.Value, False))
                End If

                Dim panelNodes As XmlNodeList = node.SelectNodes("RibbonPanel")

                For Each panelNode As XmlNode In panelNodes
                    ProcessPanelNode(tab, panelNode)
                Next
            Next
        End Sub

        Private Sub ProcessPanelNode(ByVal tab As RibbonTab, ByVal node As XmlNode)
            Dim displayName As String = XmlUtilities.GetAttributeValue(Of String)(node, "displayName")
            Dim internalName As String = node.Attributes("internalName").Value
            Dim targetPanel As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetPanel")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")

            Dim panel As RibbonPanel = tab.RibbonPanels.OfType(Of RibbonPanel)().SingleOrDefault(Function(p) p.InternalName = internalName)

            If panel Is Nothing Then
                panel = tab.RibbonPanels.Add(displayName, internalName, _addinGuid, If(String.IsNullOrEmpty(targetPanel), String.Empty, targetPanel), If(insertBefore.HasValue, insertBefore.Value, False))
            End If

            For Each childNode As XmlNode In node.ChildNodes
                Dim processMethod As Action(Of RibbonPanel, XmlNode) = Nothing

                Select Case childNode.Name
                    Case "Button"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessButtonNode)
                        Exit Select

                    Case "Separator"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessSeparatorNode)
                        Exit Select

                    Case "ButtonPopup"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessButtonPopupNode)
                        Exit Select

                    Case "Popup"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessPopupNode)
                        Exit Select

                    Case "ComboBox"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessComboBoxNode)
                        Exit Select

                    Case "Gallery"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessGalleryNode)
                        Exit Select

                    Case "Macro"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessMacroNode)
                        Exit Select

                    Case "SplitButton"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessSplitButtonNode)
                        Exit Select

                    Case "SplitButtonMRU"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessSplitButtonMRUNode)
                        Exit Select

                    Case "TogglePopup"
                        processMethod = New Action(Of RibbonPanel, XmlNode)(AddressOf ProcessTogglePopupNode)
                        Exit Select
                    Case Else

                        Continue For

                End Select

                If processMethod IsNot Nothing Then
                    Try
                        processMethod.Invoke(panel, childNode)
                    Catch
                    End Try
                End If
            Next
        End Sub

        Private Sub ProcessButtonNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            controls.AddButton(controlDef, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
        End Sub

        Private Sub ProcessSeparatorNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            controls.AddSeparator(If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
        End Sub

        Private Sub ProcessButtonPopupNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddButtonPopup(buttons, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Sub ProcessPopupNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddPopup(controlDef, buttons, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Sub ProcessComboBoxNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ComboBoxDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ComboBoxDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            controls.AddComboBox(controlDef, If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))

            Dim nodes As XmlNodeList = node.SelectNodes("ComboItem")

            For Each comboItemNode As XmlNode In nodes
                Dim comboItem As String = comboItemNode.Attributes("item").Value

                Dim index As System.Nullable(Of Integer) = XmlUtilities.GetAttributeValueAsNullable(Of Integer)(comboItemNode, "index")

                controlDef.AddItem(comboItem, If(index.HasValue, index.Value, 0))
            Next
        End Sub

        Private Sub ProcessGalleryNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

            Dim displayAsCombo As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "displayAsCombo")
            Dim width As System.Nullable(Of Integer) = XmlUtilities.GetAttributeValueAsNullable(Of Integer)(node, "width")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddGallery(buttons, If(displayAsCombo.HasValue, displayAsCombo.Value, False), If(width.HasValue, width.Value, 15), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Sub ProcessMacroNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As MacroControlDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), MacroControlDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            controls.AddMacro(controlDef, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
        End Sub

        Private Sub ProcessSplitButtonNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddSplitButton(controlDef, buttons, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Sub ProcessSplitButtonMRUNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddSplitButtonMRU(buttons, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Sub ProcessTogglePopupNode(ByVal panel As RibbonPanel, ByVal node As XmlNode)
            Dim commandName As String = node.Attributes("internalName").Value

            Dim controlDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

            Dim useLargeIcon As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "useLargeIcon")
            Dim showText As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "showText")
            Dim targetControl As String = XmlUtilities.GetAttributeValue(Of String)(node, "targetControl")
            Dim insertBefore As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "insertBefore")
            Dim isInSlideout As System.Nullable(Of Boolean) = XmlUtilities.GetAttributeValueAsNullable(Of Boolean)(node, "isInSlideout")

            Dim slideout As Boolean = If(isInSlideout.HasValue, isInSlideout.Value, False)

            Dim controls As CommandControls = (If(slideout, panel.SlideoutControls, panel.CommandControls))

            Dim buttons As ObjectCollection = GetButtons(node)

            If buttons.Count > 0 Then
                controls.AddTogglePopup(controlDef, buttons, If(useLargeIcon.HasValue, useLargeIcon.Value, False), If(showText.HasValue, showText.Value, True), If(String.IsNullOrEmpty(targetControl), String.Empty, targetControl), If(insertBefore.HasValue, insertBefore.Value, False))
            End If
        End Sub

        Private Function GetButtons(ByVal node As XmlNode) As ObjectCollection
            Dim buttons As ObjectCollection = _Application.TransientObjects.CreateObjectCollection(Type.Missing)

            Dim nodes As XmlNodeList = node.SelectNodes("Button")

            For Each buttonNode As XmlNode In nodes
                Dim commandName As String = buttonNode.Attributes("internalName").Value

                Dim buttonDef As ButtonDefinition = TryCast(_Application.CommandManager.ControlDefinitions(commandName), ButtonDefinition)

                If buttonDef IsNot Nothing Then
                    buttons.Add(buttonDef)
                End If
            Next

            Return buttons
        End Function
    End Class

    Class XmlUtilities
        Public Shared Function GetAttributeValueAsNullable(Of T As Structure)(ByVal node As XmlNode, ByVal attributeName As String) As System.Nullable(Of T)
            Dim attr As XmlAttribute = TryCast(node.Attributes.GetNamedItem(attributeName), XmlAttribute)

            If attr IsNot Nothing Then
                Dim converter As TypeConverter = TypeDescriptor.GetConverter(GetType(T))

                Return DirectCast(converter.ConvertFrom(attr.Value), T)
            End If

            Return Nothing
        End Function

        Public Shared Function GetAttributeValue(Of T As Class)(ByVal node As XmlNode, ByVal attributeName As String) As T
            Dim attr As XmlAttribute = TryCast(node.Attributes.GetNamedItem(attributeName), XmlAttribute)

            If attr IsNot Nothing Then
                Dim converter As TypeConverter = TypeDescriptor.GetConverter(GetType(T))

                Return DirectCast(converter.ConvertFrom(attr.Value), T)
            End If

            Return Nothing
        End Function
    End Class
End Namespace
