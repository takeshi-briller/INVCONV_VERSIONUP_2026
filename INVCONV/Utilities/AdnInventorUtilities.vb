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
Imports System.Text
Imports Microsoft.Win32
Imports System.Reflection
Imports System.Collections.Generic
Imports System.Runtime.InteropServices

Imports Inventor

Namespace Autodesk.ADN.Utility.InventorUtils

    '------------------------------------------------------------
    ' Description: A general purpose Inventor API utility class
    '
    '------------------------------------------------------------
    Public Class AdnInventorUtilities
        Private Shared _Tolerance As Double = 0.0001

        Public Shared Property AddInGuid() As String
            Get
                Return m_AddInGuid
            End Get
            Friend Set(ByVal value As String)
                m_AddInGuid = value
            End Set
        End Property
        Private Shared m_AddInGuid As String

        Public Shared Property InvApplication() As Inventor.Application
            Get
                Return m_InvApplication
            End Get
            Friend Set(ByVal value As Inventor.Application)
                m_InvApplication = value
            End Set
        End Property
        Private Shared m_InvApplication As Inventor.Application

        Public Shared Sub Initialize(ByVal Application As Inventor.Application, ByVal addinType As Type)
            InvApplication = Application

            AddInGuid = addinType.GUID.ToString("B")
        End Sub


        Public Shared Function ToArray(ByVal point As Point) As Double()
            Return New Double() {point.X, point.Y, point.Z}
        End Function

        '------------------------------------------------------------
        ' Use: Late-binded method to retrieve ObjectType property
        '
        '------------------------------------------------------------
        Public Shared Function GetInventorType(ByVal obj As [Object]) As ObjectTypeEnum
            Try
                Dim objType As System.Object = obj.[GetType]().InvokeMember("Type", System.Reflection.BindingFlags.GetProperty, Nothing, obj, Nothing, Nothing, _
                 Nothing, Nothing)

                Return DirectCast(objType, ObjectTypeEnum)
            Catch
                'error... 
                Return ObjectTypeEnum.kGenericObject
            End Try
        End Function

        '------------------------------------------------------------
        ' Use: Late-binded method to get object property based
        '      on name.
        '------------------------------------------------------------
        Public Shared Function GetProperty(ByVal obj As System.Object, ByVal [property] As String) As System.Object
            Try
                Dim objType As System.Object = obj.[GetType]().InvokeMember([property], System.Reflection.BindingFlags.GetProperty, Nothing, obj, Nothing, Nothing, _
                 Nothing, Nothing)

                Return objType
            Catch
                Return Nothing
            End Try
        End Function

        '------------------------------------------------------------
        'Use: Returns Plane object from input entity. Supports Face, Workplane and Faces.
        '
        '------------------------------------------------------------
        Public Shared Function GetPlane(ByVal planarEntity As Object) As Plane
            If TypeOf planarEntity Is Face Then
                Dim face As Face = TryCast(planarEntity, Face)

                Return TryCast(face.Geometry, Plane)
            End If

            If TypeOf planarEntity Is WorkPlane Then
                Dim workplane As WorkPlane = TryCast(planarEntity, WorkPlane)

                Return workplane.Plane
            End If

            If TypeOf planarEntity Is Faces Then
                Dim face As Face = TryCast(planarEntity, Faces)(1)
                Return TryCast(face.Geometry, Plane)
            End If

            Return Nothing
        End Function

        '------------------------------------------------------------
        'Use: Returns Normal as UnitVetor for different type of input entities.
        '
        '------------------------------------------------------------
        Public Shared Function GetNormal(ByVal planarEntity As Object) As UnitVector
            If TypeOf planarEntity Is Face Then
                Dim face As Face = TryCast(planarEntity, Face)

                Return GetFaceNormal(face)
            End If

            If TypeOf planarEntity Is WorkPlane Then
                Dim workplane As WorkPlane = TryCast(planarEntity, WorkPlane)

                Return workplane.Plane.Normal
            End If

            If TypeOf planarEntity Is Faces Then
                Dim face As Face = TryCast(planarEntity, Faces)(1)
                Return GetFaceNormal(face)
            End If

            Return Nothing
        End Function

        '------------------------------------------------------------
        'Use: Returns Normal as UnitVector for input Face.
        '
        '------------------------------------------------------------
        Public Shared Function GetFaceNormal(ByVal face As Face, ByVal point As Point) As UnitVector
            Dim evaluator As SurfaceEvaluator = face.Evaluator

            Dim points As Double() = {point.X, point.Y, point.Z}

            Dim guessParams As Double() = New Double(1) {}
            Dim maxDev As Double() = New Double(1) {}
            Dim Params As Double() = New Double(1) {}
            Dim sol As SolutionNatureEnum() = New SolutionNatureEnum(1) {}

            evaluator.GetParamAtPoint(points, guessParams, maxDev, Params, sol)

            Dim normal As Double() = New Double(2) {}

            evaluator.GetNormal(Params, normal)

            Return InvApplication.TransientGeometry.CreateUnitVector(normal(0), normal(1), normal(2))
        End Function

        '------------------------------------------------------------
        'Use: Returns Normal as UnitVector for input Face.
        '
        '------------------------------------------------------------
        Public Shared Function GetFaceNormal(ByVal face As Face) As UnitVector
            Dim evaluator As SurfaceEvaluator = face.Evaluator

            Dim points As Double() = {face.PointOnFace.X, face.PointOnFace.Y, face.PointOnFace.Z}

            Dim guessParams As Double() = New Double(1) {}
            Dim maxDev As Double() = New Double(1) {}
            Dim Params As Double() = New Double(1) {}
            Dim sol As SolutionNatureEnum() = New SolutionNatureEnum(1) {}

            evaluator.GetParamAtPoint(points, guessParams, maxDev, Params, sol)

            Dim normal As Double() = New Double(2) {}

            evaluator.GetNormal(Params, normal)

            Return InvApplication.TransientGeometry.CreateUnitVector(normal(0), normal(1), normal(2))
        End Function

        '------------------------------------------------------------
        ' Use: Returns an UnitVector orthogonal to input vector
        '
        '------------------------------------------------------------
        Public Shared Function GetOrthoVector(ByVal vector As UnitVector) As UnitVector
            If Math.Abs(vector.Z) < _Tolerance Then
                Return InvApplication.TransientGeometry.CreateUnitVector(0, 0, 1)
            ElseIf Math.Abs(vector.Y) < _Tolerance Then
                Return InvApplication.TransientGeometry.CreateUnitVector(0, 1, 0)
            Else
                'Expr: - xx'/y = y'
                Return InvApplication.TransientGeometry.CreateUnitVector(1, -vector.X / vector.Y, 0)
            End If
        End Function

        '------------------------------------------------------------
        ' Use: Returns two orthogonal vectors depending on the input normal
        '
        '------------------------------------------------------------
        Public Shared Sub GetOrthoBase(ByVal normal As UnitVector, ByRef xAxis As UnitVector, ByRef yAxis As UnitVector)
            xAxis = GetOrthoVector(normal)

            yAxis = normal.CrossProduct(xAxis)
        End Sub

        '------------------------------------------------------------
        ' Use: Projects input point onto input plane and returns projected point
        '
        '------------------------------------------------------------
        Public Shared Function ProjectOnPlane(ByVal point As Point, ByVal plane As Plane) As Point
            Try
                Dim measureTools As MeasureTools = InvApplication.MeasureTools

                Dim minDist As Double
                Dim contextObj As Object = Nothing

                minDist = measureTools.GetMinimumDistance(DirectCast(point, Object), plane, InferredTypeEnum.kNoInference, InferredTypeEnum.kNoInference, contextObj)

                Dim context As NameValueMap = TryCast(contextObj, NameValueMap)

                Dim projectedPoint As Point = TryCast(context.get_Item(3), Point)

                Return projectedPoint
            Catch
                Return Nothing
            End Try
        End Function

        '------------------------------------------------------------
        ' Use: Displays Open Dialog and returns filename selected by user
        '
        '------------------------------------------------------------
        Public Shared Function ShowOpenDialog(ByVal title As String, ByVal filter As String) As String
            Try
                Dim InvApp As Inventor.Application = AdnInventorUtilities.InvApplication

                Dim pathInit As String = InvApp.DesignProjectManager.ActiveDesignProject.WorkspacePath

                If pathInit = String.Empty Then
                    pathInit = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop)
                End If

                Dim fi As New System.IO.FileInfo(pathInit)

                Dim fileDlg As Inventor.FileDialog = Nothing
                InvApp.CreateFileDialog(fileDlg)

                fileDlg.Filter = filter
                fileDlg.FilterIndex = 1
                fileDlg.DialogTitle = title
                fileDlg.InitialDirectory = fi.DirectoryName
                fileDlg.FileName = ""
                fileDlg.MultiSelectEnabled = False
                fileDlg.OptionsEnabled = False
                fileDlg.CancelError = True
                fileDlg.SuppressResolutionWarnings = True

                fileDlg.ShowOpen()

                Return fileDlg.FileName
            Catch
                Return String.Empty
            End Try
        End Function

        '------------------------------------------------------------
        ' Use: Read attribute and returns its value in out parameter. 
        '      Returns true if attribute exists, false otherwise
        '
        '------------------------------------------------------------
        Public Shared Function ReadAttribute(ByVal target As Object, ByVal setName As String, ByVal attName As String, ByRef value As Object, ByRef type As ValueTypeEnum) As Boolean
            value = Nothing
            type = ValueTypeEnum.kIntegerType

            Try
                Dim sets As AttributeSets = TryCast(AdnInventorUtilities.GetProperty(target, "AttributeSets"), AttributeSets)

                If sets Is Nothing Then
                    Return False
                End If

                If Not sets.get_NameIsUsed(setName) Then
                    Return False
                End If

                Dim [set] As AttributeSet = sets(setName)

                If Not [set].get_NameIsUsed(attName) Then
                    Return False
                End If

                Dim att As Inventor.Attribute = [set](attName)

                type = att.ValueType

                value = att.Value

                Return True
            Catch
                Return False
            End Try
        End Function

        '------------------------------------------------------------
        ' Use: Returns parameter value as string
        '
        '------------------------------------------------------------
        Public Shared Function GetStringFromValue(ByVal parameter As Parameter) As String
            Try
                If TypeOf parameter.Value Is String OrElse TypeOf parameter.Value Is Boolean Then
                    Return parameter.Value.ToString()
                End If

                Return InvApplication.UnitsOfMeasure.GetStringFromValue(parameter.ModelValue, parameter.get_Units())
            Catch
                Return "*Error*"
            End Try
        End Function

        '------------------------------------------------------------
        ' Use: Return string from API value
        '
        '------------------------------------------------------------
        Public Shared Function GetStringFromAPILength(ByVal value As Double) As String
            Try
                Dim uom As UnitsOfMeasure = InvApplication.ActiveDocument.UnitsOfMeasure

                Dim strValue As String = uom.GetStringFromValue(value, UnitsTypeEnum.kDefaultDisplayLengthUnits)

                Return strValue
            Catch
                Return "*Error*"
            End Try
        End Function
    End Class

    Public Enum SupportedSoftwareVersionEnum
        kSupportedSoftwareVersionLessThan
        kSupportedSoftwareVersionGreaterThan
        kSupportedSoftwareVersionEqualTo
        kSupportedSoftwareVersionNotEqualTo
    End Enum

    Public Class AdnAddInRegistration
        Private Class RegInfo
#Region "Fields"

            Private _addinGuid As String
            Private _description As String
            Private _title As String

#End Region

            Public Sub New(ByVal t As Type)
                _addinGuid = t.GUID.ToString("B")
                Dim attrs As Object() = t.Assembly.GetCustomAttributes(False)

                _title = String.Empty
                _description = String.Empty

                For Each attr As Object In attrs
                    Dim titleAttr As AssemblyTitleAttribute = TryCast(attr, AssemblyTitleAttribute)

                    If titleAttr IsNot Nothing Then
                        _title = titleAttr.Title
                    End If
                    Dim descriptionAttr As AssemblyDescriptionAttribute = TryCast(attr, AssemblyDescriptionAttribute)

                    If descriptionAttr IsNot Nothing Then
                        _description = descriptionAttr.Description
                    End If
                Next
            End Sub

            Public ReadOnly Property AddInGuid() As String
                Get
                    Return _addinGuid
                End Get
            End Property

            Public ReadOnly Property Description() As String
                Get
                    Return _description
                End Get
            End Property

            Public ReadOnly Property Title() As String
                Get
                    Return _title
                End Get
            End Property
        End Class

        Public Shared Sub RegisterAddIn(ByVal t As Type, ByVal supportedSoftwareVersion As SupportedSoftwareVersionEnum, ByVal softwareVersion As String, ByVal loadOnStartup As Boolean, ByVal addinVersion As String)
            Dim info As New RegInfo(t)

            Using keyClsid As RegistryKey = Registry.ClassesRoot.CreateSubKey("CLSID\" & info.AddInGuid)
                keyClsid.SetValue(Nothing, info.Title)
                keyClsid.CreateSubKey("Implemented Categories\{39AD2B5C-7A29-11D6-8E0A-0010B541CAA8}")

                Using keySettings As RegistryKey = keyClsid.CreateSubKey("Settings")
                    keySettings.SetValue("AddInType", "Standard")
                    keySettings.SetValue("LoadOnStartup", (If(loadOnStartup, "1", "0")))

                    Select Case supportedSoftwareVersion
                        Case SupportedSoftwareVersionEnum.kSupportedSoftwareVersionEqualTo
                            keySettings.SetValue("SupportedSoftwareVersionEqualTo", softwareVersion)
                            Exit Select
                        Case SupportedSoftwareVersionEnum.kSupportedSoftwareVersionGreaterThan
                            keySettings.SetValue("SupportedSoftwareVersionGreaterThan", softwareVersion)
                            Exit Select
                        Case SupportedSoftwareVersionEnum.kSupportedSoftwareVersionLessThan
                            keySettings.SetValue("SupportedSoftwareVersionLessThan", softwareVersion)
                            Exit Select
                        Case SupportedSoftwareVersionEnum.kSupportedSoftwareVersionNotEqualTo
                            keySettings.SetValue("SupportedSoftwareVersionNotEqualTo", softwareVersion)
                            Exit Select
                        Case Else
                            keySettings.SetValue("SupportedSoftwareVersionGreaterThan", softwareVersion)
                            Exit Select
                    End Select

                    keySettings.SetValue("Version", addinVersion)
                End Using

                Using keyDescription As RegistryKey = keyClsid.CreateSubKey("Description")
                    keyDescription.SetValue(Nothing, info.Description)
                End Using
            End Using
        End Sub

        Public Shared Sub UnregisterAddIn(ByVal t As Type)
            Dim info As New RegInfo(t)

            Using keyClsid As RegistryKey = Registry.ClassesRoot.OpenSubKey("CLSID\" & info.AddInGuid, True)
                keyClsid.DeleteSubKey("Implemented Categories\{39AD2B5C-7A29-11D6-8E0A-0010B541CAA8}")
                keyClsid.DeleteSubKey("Settings")
                keyClsid.DeleteSubKey("Description")
            End Using
        End Sub
    End Class

    ' An extra utility class for iLogic
    ' 
    ' Requires extra reference to "Autodesk.iLogic.Interfaces.dll"

    'class iLogicUtilities
    '{
    '    private static string iLogicAddinGuid = "{3BDD8D79-2179-4B11-8A5A-257B1C0263AC}";

    '    private static IiLogicAutomation _iLogicAutomation = null;

    '    public static IiLogicAutomation GetiLogicAutomation()
    '    {
    '        try
    '        {
    '            if (_iLogicAutomation == null)
    '            {
    '                Inventor.ApplicationAddIn addin =
    '                    AdnInventorUtilities.InventorApplication.ApplicationAddIns.get_ItemById(iLogicAddinGuid);

    '                if (addin.Activated == false)
    '                    addin.Activate();

    '                _iLogicAutomation = (IiLogicAutomation)addin.Automation;
    '            }

    '            return _iLogicAutomation;
    '        }
    '        catch
    '        {
    '            return null;
    '        }
    '    }
    '}
End Namespace
