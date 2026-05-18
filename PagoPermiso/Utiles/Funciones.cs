using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;

namespace PagoPermiso.Utiles
{
    public class Funciones
    {
        public static bool validaPatente(string patente)
        {
            return Regex.IsMatch(patente, "^[a-z-A-Z]{4}[0-9]{2}$");
        }

        public static bool validaPatente1(string patente)
        {
            return Regex.IsMatch(patente, "^[a-z-A-Z]{2}[0-9]{4}$");
        }

        public static bool validaPatente2(string patente)
        {
            return Regex.IsMatch(patente, "^[a-z-A-Z]{3}[0-9]{3}$");
        }

        //public static string validaPatente(string patente)
        //{
        //    MatchCollection matches;
        //    Regex regex;

        //    string Phrase = patente;

        //    regex = new Regex(@"([A-Z])");
        //    matches = regex.Matches(Phrase);
        //    string LetraPatente = matches.Count.ToString();

        //    if (LetraPatente == "4")
        //    {
        //        patente = patente.Insert(4, " ");
        //    }
        //    else if (LetraPatente == "3")
        //    {
        //        patente = patente.Insert(3, " ");
        //    }
        //    else
        //    {
        //        patente = patente.Insert(2, " ");
        //    }

        //    return patente.ToUpper();
        //}

        public static long soloNumeros(string numero)
        {
            string nuevoNumero = "";
            int iniciarCuenta = 0;

            if (numero == null || numero == "") return 0;

            if (numero.Substring(0, 1) == "-" && numero.Length > 1)
            {
                iniciarCuenta = 1;
                nuevoNumero = "-";
            }

            Regex regex = new Regex("^\\d+$");

            for (int contar = iniciarCuenta; contar <= numero.Length - 1; contar++)
            {
                if (regex.IsMatch(numero.Substring(contar, 1)))
                {
                    nuevoNumero = nuevoNumero + numero.Substring(contar, 1);
                }
            }

            try
            {
                return Int64.Parse(nuevoNumero);
            }
            catch (Exception ex)
            {
            }

            return 0;
        }

        public static string digitoVerificadorRut(long rut)
        {
            int multiplicador = 2;
            int total = 0;
            string digitoVerificador = "";

            for (int c = rut.ToString().Length - 1; c > -1; c--)
            {
                total = total + int.Parse(rut.ToString().Substring(c, 1)) * multiplicador;

                multiplicador++;
                if (multiplicador > 7) multiplicador = 2;
            }

            total = total % 11;
            total = 11 - total;

            digitoVerificador = total.ToString();

            if (digitoVerificador == "11") digitoVerificador = "0";
            if (digitoVerificador == "10") digitoVerificador = "K";

            return digitoVerificador;
        }

        public static int rutSinDigitoVerificador(string rut)
        {
            string nuevoRut = "";

            try
            {
                nuevoRut = rut;
            }
            catch (Exception ex)
            {
            }

            try
            {
                if (nuevoRut.Substring(nuevoRut.Length - 2, 1) == "-")
                {
                    nuevoRut = nuevoRut.Substring(0, nuevoRut.Length - 2);
                }
            }
            catch (Exception ex)
            {
            }

            nuevoRut = soloNumeros(nuevoRut).ToString();

            try
            {
                if (nuevoRut.Length > 8 && nuevoRut.Substring(nuevoRut.Length - 1, 1) == digitoVerificadorRut(int.Parse(nuevoRut.Substring(0, nuevoRut.Length - 1))))
                {
                    nuevoRut = nuevoRut.Substring(0, nuevoRut.Length - 1);
                }
            }
            catch (Exception ex)
            {
            }

            return Convert.ToInt32(soloNumeros(nuevoRut));
        }

        public static DataSet ArrayOfXElementToDataSet(ServiceReference1.ArrayOfXElement arrayOfXElement)
        {
            var strSchema = arrayOfXElement.Nodes[0].ToString();
            var strData = arrayOfXElement.Nodes[1].ToString();
            var strXml = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n\t<DataSet>";
            strXml += strSchema + strData;
            strXml += "</DataSet>";

            DataSet ds = new DataSet("TestDataSet");
            ds.ReadXml(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(strXml)));

            return ds;
        }

        private static string fechaValida(string fecha)
        {
            string fecha2 = "";

            try
            {
                fecha2 = DateTime.Parse(fecha).ToString("dd-MM-yyyy");
            }
            catch (Exception ex)
            {
            }

            return fecha2;
        }

        private static string ValidarRut(string rutExcel)
        {
            string rutSinFormato = rutExcel.Replace("-", "");
            string rutFormateado = String.Empty;

            //obtengo la parte numerica del RUT
            string rutTemporal = rutSinFormato.Substring(0, rutSinFormato.Length - 1);

            //obtengo el Digito Verificador del RUT
            string dv = rutSinFormato.Substring(rutSinFormato.Length - 1, 1);

            Int64 rut;

            //aqui convierto a un numero el RUT si ocurre un error lo deja en CERO
            if (!Int64.TryParse(rutTemporal, out rut))
            {
                rut = 0;
            }

            //este comando es el que formatea con los separadores de miles
            rutFormateado = rut.ToString("N0");

            if (rutFormateado.Equals("0"))
            {
                rutFormateado = string.Empty;
            }
            else
            {
                //si no hubo problemas con el formateo agrego el DV a la salida
                rutFormateado += "-" + dv;

                //y hago este replace por si el servidor tuviese configuracion anglosajona y reemplazo las comas por puntos
                rutFormateado = rutFormateado.Replace(",", ".");
            }
            return rutFormateado;
        }

        public static string GenerarPDF(string rut_, string patente_, string neto_cuota_, string fecha_vencimiento_, string nuevoID
            , string dv_patente_, string marca_, string modelo_, string anio_, string tipo_vehiculo_, string motor_
            , string color_, string chasis_, string puertas_, string asientos_, string tara_, string codigo_sii_
            , string tasacion_, string cilindrada_, string combustible_, string transmision_, string equipamiento_
            , string nombre_propietario_, string domicilio_propietario_, string comuna_, string telefono_propietario_
            , string pago_total_, string sello_verde_, string comuna_anterior_, string zona_franca_, string carga_, string multa_
            , string fechaPermiso, string ipc_, string total_neto_, string total_pagado_, string intereses_, int valorcuota_)
        {
            string archivoPDF = nuevoID + "_" + patente_ + "_" + DateTime.Now.ToString("yyyyMMddHHmm") + ".PDF";
            string rutaInternaPdf = Path.GetFullPath("wwwroot/tmp/" + archivoPDF);
            bool conCopia = true;

            MatchCollection matches;
            Regex regex;

            string rut = ValidarRut(rut_);
            string patente = patente_;
            string neto_cuota = neto_cuota_;
            string fecha_vencimiento = fecha_vencimiento_;
            string dv_patente = dv_patente_;
            string marca = marca_;
            string modelo = modelo_;
            string anio = anio_;
            string tipo_vehiculo = tipo_vehiculo_;
            string motor = motor_;
            string color = color_;
            string chasis = chasis_;
            string puertas = puertas_;
            string asientos = asientos_;
            string tara = tara_;
            string codigo_sii = codigo_sii_;
            string tasacion = tasacion_;
            string cilindrada = cilindrada_;
            string combustible = combustible_;
            string transmision = transmision_;
            string equipamiento = equipamiento_;
            string nombre_propietario = nombre_propietario_;
            string domicilio_propietario = domicilio_propietario_;
            string comuna = comuna_;
            string telefono_propietario = telefono_propietario_;
            string pago_total = pago_total_;
            string sello_verde = sello_verde_;
            string comuna_anterior = comuna_anterior_;
            string zona_franca = zona_franca_;
            string carga = carga_;
            string multa = multa_;
            string ipc = ipc_;
            string total_neto = total_neto_;
            string total_pagado = total_pagado_;
            string intereses = intereses_;
            int valor = valorcuota_;


            regex = new Regex(@"([A-Z])");
            matches = regex.Matches(patente);
            string LetraPatente = matches.Count.ToString();

            if (LetraPatente == "4")
            {
                patente = patente.Insert(4, ".");
            }
            else if (LetraPatente == "3")
            {
                patente = patente.Insert(3, ".");
            }
            else
            {
                patente = patente.Insert(2, ".");
            }

            // valida si tiene datos antes de cambiar formato

            if (neto_cuota != "")
            {
                try
                {
                    neto_cuota = long.Parse(neto_cuota.Replace(".", "").Replace(",", ".")).ToString("N0");
                }
                catch (Exception ex) { }

            }
            if (tasacion != "")
            {
                tasacion = int.Parse(tasacion).ToString("N0");

            }
            if (pago_total != "")
            {
                pago_total = int.Parse(pago_total).ToString("N0");

            }
            if (ipc != "")
            {
                ipc = int.Parse(ipc).ToString("N0");

            }
            if (total_neto != "")
            {
                total_neto = int.Parse(total_neto).ToString("N0");

            }
            if (total_pagado != "")
            {
                total_pagado = int.Parse(total_pagado).ToString("N0");

            }
            if (intereses != "")
            {
                intereses = int.Parse(intereses).ToString("N0");

            }
            if (carga != "")
            {
                carga = int.Parse(carga).ToString("N0");

            }
            if (multa != "")
            {
                multa = int.Parse(multa).ToString("N0");

            }

            Document doc = new Document(PageSize.LETTER, 30f, 30f, 5f, 40f);
            // Indicamos donde vamos a guardar el documento

            PdfWriter writer = null;

            try
            {
                writer = PdfWriter.GetInstance(doc,
                                            new System.IO.FileStream(rutaInternaPdf, System.IO.FileMode.Create));
            }
            catch (Exception ex)
            {
                return "";
            }


            doc.AddTitle("PERMISO CIRCULACION");
            doc.AddCreator("GOSOLUTIONSCHILE");

            doc.Open();
            PdfContentByte cb = writer.DirectContent;

            // Escribimos el encabezamiento en el documento

            iTextSharp.text.Font _tituloFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.NORMAL, new BaseColor(82, 100, 205));
            iTextSharp.text.Font _standardFont2 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font _tituloFont2 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font _IDFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.RED);
            iTextSharp.text.Font _standardFont3 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6, iTextSharp.text.Font.NORMAL, new BaseColor(82, 100, 205));

            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));


            //-----------------------------imagen de fondo------------------------------------


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(Path.GetFullPath("wwwroot/img/fondo_permiso_circulacion.jpg"));
            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_RIGHT;
            float percentage = 150 / imagen.Width;
            imagen.ScalePercent(percentage * 400);
            //imagen.SetAbsolutePosition(25f, doc.PageSize.Height - 290f);
            imagen.SetAbsolutePosition(0f, 10f);
            doc.Add(imagen);


            // Timbre
            iTextSharp.text.Image imagentimbre = iTextSharp.text.Image.GetInstance(Path.GetFullPath("wwwroot/img/timbre.png"));
            imagentimbre.BorderWidth = 0;
            //imagen.Alignment = Element.ALIGN_RIGHT;
            float percentage1 = 150 / imagentimbre.Width;
            imagentimbre.ScalePercent(20);
            imagentimbre.SetAbsolutePosition(435f, doc.PageSize.Height - 290f);
            doc.Add(imagentimbre);




            //-----------------------------imagen fin-----------------------------------------


            //----------------------------------------- Codigo QR

            var url = nuevoID;

            BarcodeQRCode Qr = new BarcodeQRCode("https://www.gosolutionschile.cl/Validador.aspx?codid=" + url.ToString(), 300, 300, null);
            iTextSharp.text.Image img = Qr.GetImage();
            //img.ScaleToFit(120f, 120f);            
            img.BorderWidthTop = 1f;
            img.BorderWidthRight = 1f;
            img.BorderWidthLeft = 1f;
            img.BorderWidthBottom = 1f;
            img.SetAbsolutePosition(455f, 295f);
            img.ScaleAbsolute(128f, 128f);
            cb.AddImage(img);


            Qr = new BarcodeQRCode("https://www.gosolutionschile.cl/Validador.aspx?codid=" + url.ToString(), 300, 300, null);
            img = Qr.GetImage();
            //img.ScaleToFit(120f, 120f);
            img.BorderWidthTop = 1f;
            img.BorderWidthRight = 1f;
            img.BorderWidthLeft = 1f;
            img.BorderWidthBottom = 1f;
            img.SetAbsolutePosition(455f, 95f);
            img.ScaleAbsolute(128f, 128f);
            //img.BorderColor = BaseColor.BLUE;
            cb.AddImage(img);


            //------------------------------------------posicion validar documento--------------------------------------------
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Consulte en  https://gosolutionschile.cl/Validador.aspx - Código de validación: " + url, 315f, 285f, 0);
            cb.EndText();


            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Consulte en https://gosolutionschile.cl/Validador.aspx - Código de validación: " + url, 315f, 85f, 0);
            cb.EndText();

            //------------------------------------------ se dibuja las lineas-------------------------------------------------

            //rectangulo permiso 1
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.RoundRectangle(doc.LeftMargin - 5f, doc.PageSize.Height - 295f, doc.PageSize.Width - doc.LeftMargin * 2 + 10f, 155f, 3f);
            cb.Stroke();

            //rectangulo permiso 2
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.RoundRectangle(doc.LeftMargin - 5f, doc.PageSize.Height - 500f, (doc.PageSize.Width - doc.LeftMargin * 2) / 2, 134f, 3f);
            cb.Stroke();

            //rectangulo permiso 3
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.RoundRectangle((doc.PageSize.Width / 2) + 3f, doc.PageSize.Height - 500f, (doc.PageSize.Width - doc.LeftMargin * 2) / 2, 134f, 3f);
            cb.Stroke();

            //rectangulo permiso 4
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.RoundRectangle(doc.LeftMargin - 5f, doc.PageSize.Height - 700f, (doc.PageSize.Width - doc.LeftMargin * 2) / 2, 134f, 3f);
            cb.Stroke();

            //rectangulo permiso 5
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.RoundRectangle((doc.PageSize.Width / 2) + 3f, doc.PageSize.Height - 700f, (doc.PageSize.Width - doc.LeftMargin * 2) / 2, 134f, 3f);
            cb.Stroke();

            //--------------------------------- cuota total cuadrado--------------------------------------

            cb.SaveState();
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(550f, 575f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 2
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(550f, 540f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 3
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(550f, 505f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 4
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(316f, 295f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 5
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(368f, 295f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 6
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(420f, 295f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 7
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(316f, 95f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 8
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(368f, 95f, 20f, 20f, 3f);
            cb.FillStroke();


            //cuadrado pagado 9
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(420f, 95f, 20f, 20f, 3f);
            cb.FillStroke();
            cb.RestoreState();


            //---------------------------------------------marca X segun pago------------------------------


            if (valor == 0 || valor == 3 || valor == 4)  //Para pago total
            {
                // 1 copia
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 554, 578f, 0);
                cb.EndText();

                // 2 copia
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 424f, 298f, 0);
                cb.EndText();


                // 3 copia
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 424f, 98f, 0);
                cb.EndText();
            }


            if (valor == 1)
            {
                // 1 copia
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 554, 543f, 0);
                cb.EndText();

                //copia 2
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 320f, 298f, 0);
                cb.EndText();

                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 320f, 98f, 0);
                cb.EndText();

            }

            if (valor == 2)
            {
                //1 copia
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 554, 508f, 0);
                cb.EndText();

                //copia 2
                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 372f, 298f, 0);
                cb.EndText();

                cb.BeginText();
                cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 18f);
                cb.ShowTextAligned(Element.ALIGN_LEFT, "X", 372f, 98f, 0);
                cb.EndText();

            }

            //------------------------------ se firman las lineas entre cortadas

            //1 linea 
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.MoveTo(doc.LeftMargin, doc.PageSize.Height - 335f);
            cb.LineTo(doc.PageSize.Width - doc.LeftMargin, doc.PageSize.Height - 335f);
            cb.SetLineDash(2, 1);
            cb.Stroke();


            //2 linea 
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);

            cb.MoveTo(doc.LeftMargin, doc.PageSize.Height - 535f);
            cb.LineTo(doc.PageSize.Width - doc.LeftMargin, doc.PageSize.Height - 535f);
            cb.SetLineDash(2, 1);
            cb.Stroke();

            //--------------------------------------------posicion firma electronica texto-----------------------------------------------------
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Este documento contiene una firma electrónica avanzada", 70f, 285f, 0);
            cb.EndText();


            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Este documento contiene una firma electrónica avanzada", 70f, 85f, 0);
            cb.EndText();


            //--------------------------------------------dominio del vehiculo texto-----------------------------------------------------
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "No acredita dominio del vehículo", 110f, 295f, 0);
            cb.EndText();


            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "No acredita dominio del vehículo", 110f, 95f, 0);
            cb.EndText();



            //------------------------------------------posicion absoluta pago total--------------------------------------------------
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL", 550f, 600f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 1", 550f, 565f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 2", 550f, 530f, 0);
            cb.EndText();

            //----------------------------------------- posicion absoluta contribuyente--------------------------------------------
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "1. CONTRIBUYENTE", 23f, 550f, 90);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "2. CONTRIBUYENTE", 23f, 330f, 90);
            cb.EndText();


            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "3. CONTRIBUYENTE", 23f, 130f, 90);
            cb.EndText();


            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));

            //---------------------------------------------1 tabla--------------------------------------------------------------

            //TITULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COMPROBANTE DE PAGO DE PERMISO DE CIRCULACION", 32f, 655f, 0);
            cb.EndText();

            //N° SERIE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "N° Serie", 420f, 655f, 0);
            cb.EndText();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(482f, 654f, 100f, 10f, 2f);
            cb.Fill();
            cb.RestoreState();

            cb.SaveState();
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.SetColorFill(new BaseColor(255, 0, 0));
            cb.ShowTextAligned(Element.ALIGN_LEFT, nuevoID, 530f, 655f, 0);
            cb.EndText();
            cb.RestoreState();

            //------------------------------------------------------------------------------------------------------------

            //Nombre municipalidad

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(30f, 639f, 552f, 12f, 2f);
            cb.Fill();
            cb.RestoreState();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "I. Municipalidad de Alhué", 32f, 641f, 0);
            cb.EndText();


            //VALIDA HASTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA", 315f, 641f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaValida(fecha_vencimiento), 345f, 641f, 0);
            cb.EndText();

            //PLACA UNICA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PLACA UNICA", 435f, 641f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 12f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, patente + "-" + dv_patente, 485f, 641f, 0);
            cb.EndText();

            //--------------------------------------------------------------- Definimos la 2º linea

            //NOMBRE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "NOMBRE (O RAZON SOCIAL)", 32f, 629f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, nombre_propietario, 125f, 629f, 0);
            cb.EndText();

            //RUT
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "RUT", 315f, 629f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, rut, 345f, 629f, 0);
            cb.EndText();


            //FONO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FONO", 435f, 629f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 465f, 629f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 3º linea

            //DOMICILIO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "DOMICILIO", 32f, 617f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, domicilio_propietario, 75f, 617f, 0);
            cb.EndText();


            //COMUNA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COMUNA", 315f, 617f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, comuna, 345f, 617f, 0);
            cb.EndText();

            //FECHA EMISION
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA EMISION", 435f, 617f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaPermiso, 490f, 617f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 4º linea
            //VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VEHICULO", 32f, 605f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, tipo_vehiculo, 75f, 605f, 0);
            cb.EndText();

            //MARCA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MARCA", 165f, 605f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, marca, 205f, 605f, 0);
            cb.EndText();

            //MODELO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MODELO", 315f, 605f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, modelo, 345f, 605f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 5º linea
            //PST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PTS.", 32f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, puertas, 52f, 593f, 0);
            cb.EndText();

            //AST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AST.", 85f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, asientos, 105f, 593f, 0);
            cb.EndText();

            //KG
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "KG.", 120f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 135f, 593f, 0);
            cb.EndText();

            //CHASIS
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CHASIS", 165f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, chasis, 205f, 593f, 0);
            cb.EndText();

            //MOTOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MOTOR", 315f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, motor, 345f, 593f, 0);
            cb.EndText();

            //AÑO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AÑO", 435f, 593f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, anio, 470f, 593f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 6º linea

            //CODIGO S.I.I.
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CODIGO S.I.I.", 32f, 581f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, codigo_sii, 90f, 581f, 0);
            cb.EndText();

            //TASACION
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TASACION", 165f, 581f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, tasacion, 205f, 581f, 0);
            cb.EndText();


            //COLOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COLOR", 315f, 581f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, color, 345f, 581f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 7º linea

            //PAGO EN CUOTAS
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PAGO EN CUOTAS", 32f, 569f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 95f, 569f, 0);
            cb.EndText();

            //PAGO TOTAL
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PAGO TOTAL", 165f, 569f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, pago_total, 205f, 569f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 8º linea

            //PERM. ANT.
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PERM. ANT.", 32f, 557f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            //cb.ShowTextAligned(Element.ALIGN_LEFT, texto29, 70f, 557f, 0);
            cb.EndText();

            //CORRECCION MONETARIA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MULTA", 315f, 557f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, multa, 390f, 557f, 0);
            cb.EndText();
            //--------------------------------------------------------------------- Definimos la 9º linea

            //C.C.
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "C.C.", 32f, 545f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, cilindrada, 58f, 545f, 0);
            cb.EndText();

            ////COMB
            //cb.BeginText();
            //cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            //cb.ShowTextAligned(Element.ALIGN_LEFT, "COMB.", 85f, 545f, 0);
            //cb.EndText();

            //cb.BeginText();
            //cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            //cb.ShowTextAligned(Element.ALIGN_LEFT, combustible, 115f, 545f, 0);
            //cb.EndText();

            //TRM
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TRM.", 140f, 545f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, transmision, 160f, 545f, 0);
            cb.EndText();

            ////EQU
            //cb.BeginText();
            //cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            //cb.ShowTextAligned(Element.ALIGN_LEFT, "EQU.", 200f, 545f, 0);
            //cb.EndText();

            //cb.BeginText();
            //cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            //cb.ShowTextAligned(Element.ALIGN_LEFT, "", 225f, 545f, 0);
            //cb.EndText();

            //I.P.C
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "I.P.C", 315f, 545f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, ipc, 420f - cb.GetEffectiveStringWidth(ipc, true), 545f, 0); //415f
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 10º linea

            //SELLO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "SELLO", 32f, 533f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, sello_verde, 58f, 533f, 0);
            cb.EndText();

            //MEDIO PAGO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MEDIO PAGO", 150f, 533f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 165f, 533f, 0);
            cb.EndText();

            //INTERESES
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "INTERESES", 315f, 533f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, intereses, 420f - cb.GetEffectiveStringWidth(intereses, true), 533f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 11º linea

            //USUARIO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "USUARIO", 32f, 521f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "" + "      COMB. " + combustible, 58f, 521f, 0);
            cb.EndText();

            //TOTAL A PAGAR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL NETO", 315f, 521f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, total_neto, 420f - cb.GetEffectiveStringWidth(total_neto, true), 521f, 0);
            cb.EndText();

            //---------------------------------------------------------------------

            //TOTAL A PAGAR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL A PAGAR", 315f, 509f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, total_pagado, 420f - cb.GetEffectiveStringWidth(total_pagado, true), 509f, 0);
            cb.EndText();

            //---------------------------------------------2 tabla--------------------------------------------------------------

            //TITULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PERMISO DE CIRCULACION", 32f, 430f, 0);
            cb.EndText();

            //N° SERIE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "N° Serie", 420f, 430f, 0);
            cb.EndText();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(482f, 429f, 100f, 10f, 2f);
            cb.Fill();
            cb.RestoreState();

            cb.SaveState();
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.SetColorFill(new BaseColor(255, 0, 0));
            cb.ShowTextAligned(Element.ALIGN_LEFT, nuevoID, 530f, 430f, 0);
            cb.EndText();
            cb.RestoreState();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(30f, 412f, 268f, 12f, 2f);
            cb.Fill();
            cb.RestoreState();

            //Nombre municipalidad
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "I. Municipalidad de Alhué", 32f, 415f, 0);
            cb.EndText();

            //AÑO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Periodo", 245f, 415f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, DateTime.Now.Year.ToString(), 280f, 415f, 0);
            cb.EndText();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(313f, 399f, 140f, 25f, 2f);
            cb.Fill();
            cb.RestoreState();

            //VALIDA HASTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VALIDO HASTA", 315f, 415f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaValida(fecha_vencimiento), 318f, 405f, 0);
            cb.EndText();

            //PLACA UNICA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PLACA UNICA", 395f, 415f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 12f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, patente + "-" + dv_patente, 383f, 402f, 0);
            cb.EndText();

            //--------------------------------------------------------------- Definimos la 2º linea

            //VECHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VEHICULO", 32f, 399f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, tipo_vehiculo, 68f, 399f, 0);
            cb.EndText();

            //MARCA VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MARCA", 150f, 399, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, marca, 182f, 399, 0);
            cb.EndText();


            //AÑO VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AÑO", 260f, 399, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, anio, 280f, 399, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 3º linea

            //MODELO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MODELO", 32f, 381f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, modelo, 65f, 381f, 0);
            cb.EndText();


            //AÑO VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL PAGADO", 315f, 384f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, total_pagado, 390f, 384f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 4º linea
            //COLOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COLOR", 32f, 363f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, color, 58f, 363f, 0);
            cb.EndText();

            //MOTOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MOTOR", 182f, 363f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, motor, 215f, 363f, 0);
            cb.EndText();

            //CODIGO SII
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CODIGO S.I.I", 315f, 365f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, codigo_sii, 390f, 365f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 5º linea
            //CARGA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CARGA", 32f, 349f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, carga, 58f, 349f, 0);
            cb.EndText();

            //AST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AST.", 95f, 349f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, asientos, 120f, 349f, 0);
            cb.EndText();

            //PST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PTS.", 150f, 349f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, puertas, 170f, 349f, 0);
            cb.EndText();

            //C.C.
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "C.C.", 315f, 349f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 335f, 349f, 0);
            cb.EndText();

            //COMBUSTIBLE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COMB.", 380f, 349f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, combustible, 410f, 349f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 6º linea

            //CONTRIBUYENTE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CONTRIBUYENTE", 32f, 333f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, nombre_propietario, 90f, 333f, 0);
            cb.EndText();

            //TRM
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TRM.", 315f, 333f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, transmision, 335f, 333f, 0);
            cb.EndText();


            //COMBUSTIBLE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "EQU.", 380f, 333f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, equipamiento, 410f, 333f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 7º linea

            //RUT
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "RUT", 32f, 317f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, rut, 65f, 317f, 0);
            cb.EndText();

            //RUT
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA EMISION", 150f, 317f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaPermiso, 210f, 317f, 0);
            cb.EndText();

            //CUOTA 1
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 1", 315f, 317f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 335f, 317f, 0);
            cb.EndText();


            //CUOTA 2
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 2", 368f, 317f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 410f, 317f, 0);
            cb.EndText();


            //TOTAL
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL", 420f, 317f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 410f, 317f, 0);
            cb.EndText();

            //---------------------------------------------3 tabla--------------------------------------------------------------


            //TITULO                
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PERMISO DE CIRCULACION", 32f, 230f, 0);
            cb.EndText();

            //N° SERIE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "N° Serie", 420f, 230f, 0);
            cb.EndText();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(482f, 229f, 100f, 10f, 2f);
            cb.Fill();
            cb.RestoreState();

            cb.SaveState();
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.SetColorFill(new BaseColor(255, 0, 0));
            cb.ShowTextAligned(Element.ALIGN_LEFT, nuevoID, 530f, 230f, 0);
            cb.EndText();
            cb.RestoreState();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(30f, 212f, 268f, 12f, 2f);
            cb.Fill();
            cb.RestoreState();

            //Nombre municipalidad
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "I. Municipalidad de Alhué", 32f, 215f, 0);
            cb.EndText();


            //AÑO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Periodo", 245f, 215f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, DateTime.Now.Year.ToString(), 280f, 215f, 0);
            cb.EndText();

            cb.SaveState();
            cb.SetRGBColorFill(222, 222, 222);
            cb.RoundRectangle(313f, 199f, 140f, 25f, 2f);
            cb.Fill();
            cb.RestoreState();

            //VALIDA HASTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VALIDO HASTA", 315f, 215f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaValida(fecha_vencimiento), 318f, 205f, 0);
            cb.EndText();

            //PLACA UNICA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 7f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PLACA UNICA", 395f, 215f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 12f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, patente + "-" + dv_patente, 383f, 202f, 0);
            cb.EndText();

            //--------------------------------------------------------------- Definimos la 2º linea

            //VECHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VEHICULO", 32f, 199f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, tipo_vehiculo, 65f, 199f, 0);
            cb.EndText();

            //MARCA VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MARCA", 150f, 199f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, marca, 182f, 199f, 0);
            cb.EndText();


            //AÑO VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AÑO", 260f, 199f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, anio, 280f, 199f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 3º linea

            //COLOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MODELO", 32f, 183f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, modelo, 65f, 183f, 0);
            cb.EndText();


            //AÑO VEHICULO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL PAGADO", 315f, 183f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, total_pagado, 390f, 183f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 4º linea

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COLOR", 32f, 167f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, color, 58f, 167f, 0);
            cb.EndText();

            //MOTOR
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MOTOR", 182f, 167f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, motor, 215f, 167f, 0);
            cb.EndText();

            //CODIGO SII
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CODIGO S.I.I", 315f, 167f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, codigo_sii, 390f, 167f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 5º linea

            //CARGA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CARGA", 32f, 151f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, carga, 58f, 151f, 0);
            cb.EndText();

            //AST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "AST.", 95f, 151f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, asientos, 120f, 151f, 0);
            cb.EndText();

            //PST
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PTS.", 150f, 151f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, puertas, 170f, 151f, 0);
            cb.EndText();

            //C.C.
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "C.C.", 315f, 151f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 335f, 151f, 0);
            cb.EndText();

            //COMBUSTIBLE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COMB.", 380f, 151f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, combustible, 410f, 151f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 6º linea

            //CONTRIBUYENTE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CONTRIBUYENTE", 32f, 135f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, nombre_propietario, 90f, 135f, 0);
            cb.EndText();

            //TRM
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TRM.", 315f, 135f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, transmision, 335f, 135f, 0);
            cb.EndText();


            //COMBUSTIBLE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "EQU.", 380f, 135f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, equipamiento, 410f, 135f, 0);
            cb.EndText();

            //--------------------------------------------------------------------- Definimos la 7º linea

            //RUT
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "RUT", 32f, 119f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, rut, 65f, 119f, 0);
            cb.EndText();

            //RUT
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 6f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA EMISION", 150f, 119f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechaPermiso, 210f, 119f, 0);
            cb.EndText();

            //CUOTA 1
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 1", 315f, 119f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 335f, 119f, 0);
            cb.EndText();


            //CUOTA 2
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "CUOTA 2", 368f, 119f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 410f, 119f, 0);
            cb.EndText();

            //TOTAL
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 5f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL", 420f, 119f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "", 410f, 119f, 0);
            cb.EndText();

            doc.Close();
            writer.Close();

            return archivoPDF;
        }


        public static string GenerarComprobanteMulta(string fecha, string numfolio, string patente, string juzgado, string comuna, string rol, string fechacausa, string nombre,
            string fecharegistro, string motivo, string valor, string arancel, string total, int cantidad)
        {

            string archivoPDF = cantidad + "_COMPROBANTE_DE_PAGO_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".PDF";
            string rutaInternaPdf = Path.GetFullPath("wwwroot/tmp/Multa" + patente + "/" + archivoPDF);


            Document doc = new Document(PageSize.LETTER, 30f, 30f, 5f, 40f);
            // Indicamos donde vamos a guardar el documento

            PdfWriter writer = null;

            DateTime Hoy = DateTime.Today;
            string fecha_actual = Hoy.ToString("yyyy");
            string fecha_actualFicha = Hoy.ToString("dd/mm/yyyy");

            try
            {
                writer = PdfWriter.GetInstance(doc,
                                            new System.IO.FileStream(rutaInternaPdf, System.IO.FileMode.Create));
            }
            catch (Exception ex)
            {
                return "";
            }

            doc.AddTitle("COMPROBANTE DE PAGO MULTA");
            doc.AddCreator("GOSOLUTIONSCHILE");

            doc.Open();
            PdfContentByte cb = writer.DirectContent;

            // Escribimos el encabezamiento en el documento

            iTextSharp.text.Font _tituloFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.NORMAL, new BaseColor(82, 100, 205));
            iTextSharp.text.Font _standardFont2 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font _tituloFont2 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font _IDFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.RED);
            iTextSharp.text.Font _standardFont3 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6, iTextSharp.text.Font.NORMAL, new BaseColor(82, 100, 205));

            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));


            //-----------------------------imagen de fondo------------------------------------
            /*
                        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(Path.GetFullPath("wwwroot/img/fondo_permiso_circulacion.jpg"));
                        imagen.BorderWidth = 0;
                        imagen.Alignment = Element.ALIGN_RIGHT;
                        float percentage = 150 / imagen.Width;
                        imagen.ScalePercent(percentage * 400);
                        //imagen.SetAbsolutePosition(25f, doc.PageSize.Height - 290f);
                        imagen.SetAbsolutePosition(0f, 10f);
                        doc.Add(imagen);
            */
            iTextSharp.text.Image imagentimbre = iTextSharp.text.Image.GetInstance(Path.GetFullPath("wwwroot/img/timbre.png"));
            imagentimbre.BorderWidth = 0;
            //imagen.Alignment = Element.ALIGN_RIGHT;
            float percentage1 = 150 / imagentimbre.Width;
            imagentimbre.ScalePercent(20);
            imagentimbre.SetAbsolutePosition(435f, doc.PageSize.Height - 290f);
            doc.Add(imagentimbre);

            //--------------------------------- cuota total cuadrado--------------------------------------

            cb.SaveState();
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(480f, 690f, 100f, 10f, 2f);
            cb.FillStroke();

            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(480f, 675f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 1
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 554f, 100f, 10f, 2f);
            cb.FillStroke();


            //cuadrado pagado 2
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 539f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 3
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 524f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 4
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 509f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 5
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 494f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 6
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 479f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 7
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 464f, 100f, 10f, 2f);
            cb.FillStroke();

            //cuadrado pagado 8
            cb.SetLineWidth(0.5);
            cb.SetColorStroke(BaseColor.BLACK);
            cb.SetRGBColorFill(230, 230, 230);
            cb.RoundRectangle(314f, 429f, 200f, 30f, 2f);
            cb.FillStroke();
            cb.RestoreState();

            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("\n"));

            //---------------------------------------------1 tabla--------------------------------------------------------------

            //TITULO

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Municipalidad de Alhue", 32f, 695f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Direccíon de Transito y Transporte Público", 32f, 685f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Departamento de Permisos de Circulación", 32f, 675f, 0);
            cb.EndText();

            //N° SERIE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Fecha", 420f, 690f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "Nº Folio", 420f, 675f, 0);
            cb.EndText();

            cb.SaveState();
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.SetColorFill(new BaseColor(255, 0, 0));
            cb.ShowTextAligned(Element.ALIGN_LEFT, DateTime.Now.ToString("yyyyMMdd"), 482f, 691f, 0);
            cb.EndText();
            cb.RestoreState();

            cb.SaveState();
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.SetColorFill(new BaseColor(255, 0, 0));
            cb.ShowTextAligned(Element.ALIGN_LEFT, numfolio, 482f, 676f, 0);
            cb.EndText();
            cb.RestoreState();

            /************************************************** titulo **********************************************/
            //titulo
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "REGISTRO NACIONAL MULTAS IMPAGAS", 210f, 630f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 9f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "LEY Nº 19.676", 270f, 620f, 0);
            cb.EndText();
            /************************************************** titulo fin *******************************************/

            /************************************************** primer cuadro ****************************************/
            //PLACA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "DENOMICACION", 165f, 580f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "DETALLE", 315f, 580f, 0);
            cb.EndText();

            //PLACA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "PLACA", 165f, 555f, 0);
            cb.EndText();


            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, patente, 315f, 555f, 0);
            cb.EndText();


            //JUZGADO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "JUZGADO DE POLICIA LOCAL", 165f, 540f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, juzgado, 315f, 540f, 0);
            cb.EndText();


            //COMUNA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "COMUNA", 165f, 525f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, comuna, 315f, 525f, 0);
            cb.EndText();


            //ROLL
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "ROL CAUSA", 165f, 510f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, rol, 315f, 510f, 0);
            cb.EndText();


            //FECHA INFORME
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA INFORME", 165f, 495f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fechacausa, 315f, 495f, 0);
            cb.EndText();



            //NOMBRE
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "NOMBRE", 165f, 480f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, nombre, 315f, 480f, 0);
            cb.EndText();


            //FECHA REGISTRO
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "FECHA REGISTRO", 165f, 465f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, fecharegistro, 315f, 465f, 0);
            cb.EndText();


            //MOTIVO MULTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "MOTIVO DE MULTA", 165f, 450f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, motivo, 315f, 450f, 0);
            cb.EndText();


            /************************************************** fin primer cuadro ****************************************/

            /************************************************* TOTAL ****************************************************/

            //MOTIVO MULTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "VALOR", 250f, 410f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, valor, 315f, 410f, 0);
            cb.EndText();

            //MOTIVO MULTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "ARANCEL", 250f, 400f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, arancel, 315f, 400f, 0);
            cb.EndText();

            //MOTIVO MULTA
            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, "TOTAL", 250f, 390f, 0);
            cb.EndText();

            cb.BeginText();
            cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 8f);
            cb.ShowTextAligned(Element.ALIGN_LEFT, total, 315f, 390f, 0);
            cb.EndText();

            doc.Close();
            writer.Close();

            return archivoPDF;
        }

        public static string ComprimirRAR(string ruta, string patente)
        {
            string zipPath = patente + "_Multas.rar";

            try
            {
                String[] NombreArchivos = Directory.GetFiles(ruta, "*.PDF");

                using ZipFile zip = new ZipFile();
                zip.AddFiles(NombreArchivos, "");
                zip.Save(ruta + patente + "_Multas.rar");

            }
            catch
            {

            }

            return zipPath;
        }
    }
}
