namespace jcaillaguaTaller01.Views;
using System.Text.RegularExpressions;
public partial class vRegistro : ContentPage
{
	public vRegistro()
	{
		InitializeComponent();
	}

    private async void btnEnviarInscripcion_Clicked(object sender, EventArgs e)
    {
        // Validar campos obligatorios
        if (pkIdentificacion.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtNumero.Text) ||
                string.IsNullOrWhiteSpace(txtPaterno.Text) ||
                string.IsNullOrWhiteSpace(txtMaterno.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmacin.Text) ||
                pkCarrera.SelectedIndex == -1 ||
                pkModalidad.SelectedIndex == -1 ||
                pkCampus.SelectedIndex == -1)
        {
            await DisplayAlert("Hola", "Todos los campos son obligatorios.", "Aceptar");
            return;
        }
        string tipoIdentificacion = pkIdentificacion.SelectedItem.ToString();
        string numeroIdentificacion = txtNumero.Text.Trim();
        string telefono = txtTelefono.Text.Trim();
        string correo = txtCorreo.Text.Trim();
        string confirmarCorreo = txtConfirmacin.Text.Trim();



        // Validar identificación
        if (tipoIdentificacion == "Cedula")
        {
            if (!EsCedulaEcuatorianaValida(numeroIdentificacion))
            {
                await DisplayAlert("Error", "La cédula ecuatoriana ingresada no es válida.", "Aceptar");
                return;
            }
        }
        else if (tipoIdentificacion == "Pasaporte")
        {
            if (!Regex.IsMatch(numeroIdentificacion, @"^[A-Za-z0-9]{6,15}$"))
            {
                await DisplayAlert("Error", "El pasaporte debe tener entre 6 y 15 caracteres alfanuméricos.", "Aceptar");
                return;
            }
        }

        // --- Validar teléfono ---
        if (!Regex.IsMatch(telefono, @"^0\d{9}$"))
        {
            await DisplayAlert("Error", "El número de teléfono debe tener 10 dígitos y comenzar con 0.", "Aceptar");
            return;
        }

        // --- Validar correo electrónico ---
        if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            await DisplayAlert("Error", "El correo electrónico no tiene un formato válido.", "Aceptar");
            return;
        }

        // --- Confirmar correos iguales ---
        if (!correo.Equals(confirmarCorreo, StringComparison.OrdinalIgnoreCase))
        {
            await DisplayAlert("Error", "El correo y la confirmación no coinciden.", "Aceptar");
            return;
        }

        string salida = $" Datos para INSCRIPCION:\n\n" +
                             $"Tipo Identificación: {tipoIdentificacion}\n" +
                             $"Número: {numeroIdentificacion}\n" +
                             $"Apellidos: {txtPaterno.Text} {txtMaterno.Text}\n" +
                             $"Nombres: {txtNombres.Text}\n" +
                             $"Teléfono: {telefono}\n" +
                             $"Correo: {correo}\n" +
                             $"Carrera: {pkCarrera.SelectedItem}\n" +
                             $"Modalidad: {pkModalidad.SelectedItem}\n" +
                             $"Campus: {pkCampus.SelectedItem}";

        await DisplayAlert("Datos registrados", salida,"Aceptar");
        string fileName = $"Registro_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        try
        {
            File.WriteAllText(filePath, salida);
            await DisplayAlert("Éxito", $"Formulario enviado correctamente.\nArchivo guardado:\n{filePath}", "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo guardar el archivo.\n{ex.Message}", "Aceptar");
            return;
        }

        // Limpiar formulario 
        pkIdentificacion.SelectedIndex = -1;
        txtNumero.Text = string.Empty;
        txtPaterno.Text = string.Empty;
        txtMaterno.Text = string.Empty;
        txtNombres.Text = string.Empty;
        txtTelefono.Text = string.Empty;
        txtCorreo.Text = string.Empty;
        txtConfirmacin.Text = string.Empty;
        pkCarrera.SelectedIndex = -1;
        pkModalidad.SelectedIndex = -1;
        pkCampus.SelectedIndex = -1;
    }



    //Metodo para validad cedula si es ecuatoriana
    private bool EsCedulaEcuatorianaValida(string cedula)
    {
        if (!Regex.IsMatch(cedula, @"^\d{10}$"))
            return false;

        int provincia = int.Parse(cedula.Substring(0, 2));
        if (provincia < 1 || provincia > 24)
            return false;

        int tercerDigito = int.Parse(cedula.Substring(2, 1));
        if (tercerDigito >= 6)
            return false;

        int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
        int suma = 0;

        for (int i = 0; i < 9; i++)
        {
            int valor = int.Parse(cedula[i].ToString()) * coeficientes[i];
            if (valor >= 10) valor -= 9;
            suma += valor;
        }

        int digitoVerificador = (10 - (suma % 10)) % 10;
        return digitoVerificador == int.Parse(cedula[9].ToString());
    }
}