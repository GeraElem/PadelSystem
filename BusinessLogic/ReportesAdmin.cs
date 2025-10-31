using DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Companion;
using IContainer = QuestPDF.Infrastructure.IContainer;
using BusinessLogic.Models;
using System.Globalization;
using System.IO;
using HTMLQuestPDF;
using PuppeteerSharp;
using DataAccess.Repositories.DataAccess;
namespace BusinessLogic
{
    public static class ReportesAdmin
    {
        #region Presupuesto
        public static ReporteStreamModel Presupuesto(int id, string logoPath, int opcion)
        {
            string[] joins = {
                "Clientes.Personas",
            };
            var presupuesto = PresupuestosRepository.GetPersonalizado(id, joins);
            var documento = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Configuración de página
                    page.Size(PageSizes.A4);
                    page.MarginTop(1, Unit.Centimetre);
                    page.MarginLeft(2, Unit.Centimetre);
                    page.MarginRight(2, Unit.Centimetre);
                    page.MarginBottom((float)0.2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.PageColor(Colors.White);

                    // Encabezado
                    page.Header().Element(Encabezado(id, opcion, logoPath));

                    // Contenido (vacío por ahora)
                    page.Content().Element(container =>
                    {
                        container.Column(column =>
                        {
                            column.Spacing(10);

                            // Línea separadora
                            column.Item()
                                .PaddingVertical(5)
                                .LineHorizontal(1)
                                .LineColor(Colors.Grey.Lighten1);

                            #region Items

                            var items = PresupuestosAdmin.rpt_PresupuestoItems(id, opcion);

                            var itemsAgrupados = items.GroupBy(x => new
                            {
                                x.Renglon,
                                x.Cantidad,
                                x.Descripcion,
                                x.PrecioIndividual,
                                x.PrecioTotal
                            }).ToList();

                            column.Item().Column(col =>
                            {
                                col.Item().PaddingTop(15).Text("Por provisión de:");
                            });

                            foreach (var item in itemsAgrupados)
                            {
                                column.Item().PaddingBottom(40).Column(col =>
                                {
                                    col.Item().PaddingBottom(5).Row(row =>
                                    {
                                        var precioIndividual = item.Key.PrecioIndividual != null ? item.Key.PrecioIndividual.Value : 0;
                                        var precioTotal = item.Key.PrecioTotal != null ? item.Key.PrecioTotal : 0;
                                        row.ConstantItem(30).Text(item.Key.Renglon.ToString());
                                        row.ConstantItem(30).Text(item.Key.Cantidad.ToString());
                                        row.ConstantItem(220).Text(item.Key.Descripcion);
                                        if (opcion == 1)
                                        {
                                            row.RelativeItem().Text("");
                                            row.RelativeItem().Text("");
                                        }
                                        else
                                        {
                                            row.RelativeItem().Text("$ " + precioIndividual.ToString("N2", CultureInfo.CreateSpecificCulture("es-AR")));
                                            row.RelativeItem().Text("$ " + precioTotal.Value.ToString("N2", CultureInfo.CreateSpecificCulture("es-AR")));
                                        }
                                    });

                                    if (item.Any(x => x.Rub_Fabricado == false))
                                    {
                                        col.Item().PaddingTop(3).Row(row =>
                                        {
                                            row.ConstantItem(60).Text("");
                                            row.ConstantItem(220).Text("ACCESORIOS");
                                        });
                                    }

                                    foreach (var itemMaterial in item.Where(x => x.Rub_Fabricado == false).ToList())
                                    {
                                        col.Item().PaddingTop(3).Row(row =>
                                        {
                                            row.ConstantItem(60).Text("");
                                            row.ConstantItem(220).Text(itemMaterial.Material);
                                        });
                                    }
                                });
                            }


                            #endregion Items

                            #region Pie

                            var pies = PresupuestosAdmin.rpt_PresupuestoPie(id);

                            //foreach (var item in pies)
                            //{
                            //    column.Item().PaddingBottom(40).Column(col =>
                            //    {
                            //        col.Item().PaddingBottom(5).Row(row =>
                            //        {
                            //            row.RelativeItem().Text(item.Dato);
                            //            row.RelativeItem().Text(item.Texto);
                            //            row.RelativeItem().Text("$ " + item.Importe);
                            //        });
                            //    });
                            //}

                            foreach (var item in pies)
                            {
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().AlignLeft().Text(item.Texto + "  " + item.Dato).Bold().AlignLeft();

                                    //row.RelativeItem().Border(1).AlignLeft().Text(item.Dato);

                                    // Importe justificado a la derecha (1 fracción)
                                    if (item.Importe != 0)
                                        row.RelativeItem().AlignRight().Text("$ " + item.Importe.ToString("N2", CultureInfo.CreateSpecificCulture("es-AR"))).Bold();
                                    else
                                        row.RelativeItem().AlignRight().Text("");

                                });
                            }

                            #endregion Pie
                        });
                    });

                    // Pie de página
                    page.Footer().Element(PieDePagina());
                });
            });

            //var ms = new MemoryStream();
            //documento.GeneratePdf(ms);
            //ms.Position = 0;
            //return File(ms, "application/pdf", "Presupuesto " + presupuesto.Pres_Numero + ".pdf");
            var ms = new MemoryStream();
            documento.GeneratePdf(ms);
            ms.Position = 0;

            return new ReporteStreamModel
            {
                MemoryStream = ms,
                NombreArchivo = "PRESU_" + presupuesto.Pres_Numero 
                    + "_" + presupuesto.Pres_AA 
                    + "_" + presupuesto.Clientes.Personas.Per_Ape + ".pdf"
            };
        }

        private static Action<IContainer> Encabezado(int presId, int opcion, string logoPath)
        {
            IDocumentContainer a = null;
            var presupuestoEncabezado = PresupuestosAdmin.rpt_PresupuestosEncabezado(presId, opcion);
            return container =>
            {
                container.PaddingBottom(10).Column(column =>
                {
                    //var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "brand", "logo.png");

                    if (System.IO.File.Exists(logoPath))
                    {
                        column.Item().AlignCenter().Height(80).Image(logoPath, ImageScaling.FitArea);
                    }

                    column.Item().AlignCenter().Text("Diseño y Fabricación de Amoblamientos").Bold().FontSize(14);

                    column.Item()
                        .PaddingVertical(10)
                        .LineHorizontal(2)
                        .LineColor(Colors.Orange.Medium); // optional

                    column.Item().AlignCenter().Text(text =>
                    {
                        text.Span("Oficina").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Cocina").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Placares").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Instalaciones Comerciales").FontColor(Colors.Black).FontSize(14);
                    });

                    column.Item().PaddingTop(15).Column(col =>
                    {
                        // Título + Nº Presupuesto
                        col.Item().AlignCenter().Row(row =>
                        {
                            row.AutoItem().Text("PRESUPUESTO").Bold().FontSize(13);
                            row.ConstantItem(50);
                            row.AutoItem().Text(presupuestoEncabezado.PresupuestoNumero + " / " + presupuestoEncabezado.PresupuestoAA).Bold().FontSize(13);
                            row.ConstantItem(20);
                            row.AutoItem().Text(presupuestoEncabezado.Estado).Bold().FontSize(13);
                        });

                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.ConstantItem(60).Text("Fecha");
                            row.RelativeItem().Text(presupuestoEncabezado.PresupuestoFecha.ToString("dd/MM/yyyy"));
                        });

                        col.Item().Row(row =>
                        {
                            row.ConstantItem(60).Text("Para");
                            row.RelativeItem().Text(presupuestoEncabezado.Cliente).Bold();
                        });

                        col.Item().Row(row =>
                        {
                            row.ConstantItem(60).Text(""); // sin etiqueta
                            row.RelativeItem().Text(presupuestoEncabezado.ClienteDomicilio);
                        });

                        col.Item().Row(row =>
                        {
                            row.ConstantItem(60).Text(""); // sin etiqueta
                            row.RelativeItem().Text(presupuestoEncabezado.Localidad);
                        });

                        col.Item().Row(row =>
                        {
                            row.ConstantItem(60).Text("Referencia");
                            row.RelativeItem().Text(presupuestoEncabezado.PresupuestoReferencia).Bold();
                        });
                    });
                });
            };
        }

        private static Action<IContainer> PieDePagina()
        {
            return container =>
            {
                container.PaddingTop(10).Column(column =>
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text("WWW.GEPETOAMOBLAMIENTOS.COM.AR").FontSize(9);
                        row.RelativeItem().Text("administracion@gepetoamoblamientos.com.ar").FontSize(9);
                    });

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text("PEREZ QUINTANA 1611 Tel.: (02901) 425454 / 436700").FontSize(9);
                        row.RelativeItem().Text("USHUAIA TIERRA DEL FUEGO ARGENTINA").FontSize(9);
                    });
                });
            };
        }

        #endregion Presupuesto

        #region Condiciones Contratacion

        public static async Task<ReporteStreamModel> CondicionesContratacion(string logoPath)
        {
            // 1) Obtener HTML
            var parametro_CondicionesGenerales = ParametrosGeneralesAdmin.Get("CondicionesContratacion");
            var html = parametro_CondicionesGenerales.ParGer_Valor;

            // 2) Convertir a imagen antes de generar el PDF
            var imageBytes = await HtmlToImageAsync(html);

            // 3) Generar documento sin async adentro
            var documento = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Configuración de página
                    page.Size(PageSizes.A4);
                    page.MarginTop(1, Unit.Centimetre);
                    page.MarginLeft(2, Unit.Centimetre);
                    page.MarginRight(2, Unit.Centimetre);
                    page.MarginBottom((float)0.2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.PageColor(Colors.White);

                    // Encabezado
                    page.Header().Element(Encabezado_CondicionesContratacion(logoPath));

                    // Contenido (vacío por ahora)
                    page.Content().Element(container =>
                    {
                        container.Column(async column =>
                        {
                            column.Spacing(10);

                            var parametro_CondicionesGenerales = ParametrosGeneralesAdmin.Get("CondicionesContratacion");

                            //column.Item().Text(parametro_CondicionesGenerales.ParGer_Valor);
                            //using (var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true }))
                            //{
                            //    var page = await browser.NewPageAsync();
                            //    await page.SetContentAsync(parametro_CondicionesGenerales.ParGer_Valor);
                            //    var imageBytes = await page.ScreenshotDataAsync();

                            //    column.Item().Image(imageBytes);
                            //}

                            var html = parametro_CondicionesGenerales.ParGer_Valor;
                            //var imageBytes = await HtmlToImageAsync(html);
                            column.Item().Column(col =>
                            {
                                //col.Item().Text("ACA DEBERIA EMPEZAR LA IMAGEN CON EL HTML");
                                col.Item().Image(imageBytes, ImageScaling.FitArea);
                                //col.Item().Text("ACA DEBERIA TERMINAR LA IMAGEN CON EL HTML");
                            });
                        });
                    });

                    // Pie de página
                    page.Footer().Element(PieDePagina());
                });
            });

            var ms = new MemoryStream();
            documento.GeneratePdf(ms);
            ms.Position = 0;

            return new ReporteStreamModel
            {
                MemoryStream = ms,
                NombreArchivo = "Condiciones Contratacion.pdf"
            };
        }

        private static Action<IContainer> Encabezado_CondicionesContratacion(string logoPath)
        {
            return container =>
            {
                container.PaddingBottom(10).Column(column =>
                {
                    //var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "brand", "logo.png");

                    if (System.IO.File.Exists(logoPath))
                    {
                        column.Item().AlignCenter().Height(80).Image(logoPath, ImageScaling.FitArea);
                    }

                    column.Item().AlignCenter().Text("Diseño y Fabricación de Amoblamientos").Bold().FontSize(14);

                    column.Item()
                        .PaddingVertical(10)
                        .LineHorizontal(2)
                        .LineColor(Colors.Orange.Medium); // optional

                    column.Item().AlignCenter().Text(text =>
                    {
                        text.Span("Oficina").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Cocina").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Placares").FontColor(Colors.Black).FontSize(14);
                        text.Span(" • ").FontColor(Colors.Orange.Medium).FontSize(14);
                        text.Span("Instalaciones Comerciales").FontColor(Colors.Black).FontSize(14);
                    });

                    column.Item().PaddingTop(15).Column(col =>
                    {
                        // Título + Nº Presupuesto
                        col.Item().AlignCenter().Row(row =>
                        {
                            row.AutoItem().Text("Condiciones generales de contratación").Bold().FontSize(13);
                        });

                    });
                });
            };
        }

        public static async Task<byte[]> HtmlToImageAsync(string html, int viewportWidth = 800)
        {
            // Descargar Chromium si no está instalado
            var browserFetcher = new BrowserFetcher();
            await browserFetcher.DownloadAsync();

            // Lanzar navegador headless
            using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });

            using var page = await browser.NewPageAsync();
            await page.SetViewportAsync(new ViewPortOptions { Width = viewportWidth, Height = 1000 });

            // Cargar HTML
            await page.SetContentAsync(html, new NavigationOptions { WaitUntil = new[] { WaitUntilNavigation.Load } });

            // Capturar imagen
            var screenshot = await page.ScreenshotDataAsync(new ScreenshotOptions { FullPage = true, Type = ScreenshotType.Png });

            return screenshot;
        }

        #endregion Condiciones Contratacion
    }
}
