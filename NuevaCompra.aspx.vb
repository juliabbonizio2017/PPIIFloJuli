Public Class NuevaCompra
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnNuevaCompra_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("RegistrosCompras.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class