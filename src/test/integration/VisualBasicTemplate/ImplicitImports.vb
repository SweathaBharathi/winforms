''' <summary>
''' Checks that the Windows Forms SDK supplies the default Visual Basic imports.
''' </summary>
Friend Module ImplicitImports
    Friend Function GetImportedTypes() As Type()
        Return {GetType(DataTable), GetType(Point), GetType(Form)}
    End Function
End Module
