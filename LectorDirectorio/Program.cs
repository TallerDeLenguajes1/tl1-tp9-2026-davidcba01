// Namespaces para versiones antiguas de NET
using System;
using System.IO;

// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// ○ Al iniciar, la aplicación deberá solicitar al usuario que ingrese el path de un 
// directorio que desea analizar.
// ○ El programa debe validar si el directorio ingresado existe. Si no existe, deberá 
// notificar al usuario y solicitarle que ingrese un path válido nuevamente.

string ruta;

do
{
    Console.Write("\nIngrese la ruta del directorio que desea analizar: ");
    ruta = Console.ReadLine();

    if (!Directory.Exists(ruta))
    {
        Console.WriteLine("El directorio no existe. Intente nuevamente.");
    }

} while (!Directory.Exists(ruta));

Console.WriteLine("\nDirectorio encontrado correctamente.");
Console.WriteLine($"Directorio seleccionado: {ruta}");


// ○ Una vez que se ha proporcionado un directorio válido, la aplicación deberá listar 
// en la consola:
// ■ Todas las carpetas que se encuentran en ese path
// - Solo el nombre de carpeta
// ■ Todos los archivos que se encuentran directamente en esa carpeta
// - Junto a cada nombre de archivo, se deberá mostrar su tamaño en 
// kilobytes (KB).

Console.WriteLine("\nCARPETAS:");

string[] carpetas = Directory.GetDirectories(ruta);

foreach (string carpeta in carpetas)
{
    Console.WriteLine(Path.GetFileName(carpeta));
}

Console.WriteLine("\nARCHIVOS:");

string[] archivos = Directory.GetFiles(ruta);

foreach (string archivo in archivos)
{
    FileInfo infoArchivo = new FileInfo(archivo);

    double tamanioKB = infoArchivo.Length / 1024.0;

    Console.WriteLine($"{infoArchivo.Name} - {tamanioKB:F2} KB");
}

// ○ Después de listar los archivos, el programa creará un archivo con extensión csv, 
// llamado "reporte_archivos.csv" en el mismo directorio que se está analizando 
// (use ruta relativa para el path del mismo).
// ○ Este archivo CSV deberá contener la siguiente información en columnas 
// separadas:
// ■ Nombre del Archivo: El nombre completo del archivo (incluyendo su 
// extensión).
// ■ Tamaño (KB): El tamaño del archivo, redondeado a dos decimales.
// ■ Fecha de Última Modificación: La fecha y hora en que el archivo fue 
// modificado por última vez.

string rutaCSV = Path.Combine(ruta, "reporte_archivos.csv");

using (StreamWriter escritor = new StreamWriter(rutaCSV))
{
    // Cabecera del CSV
    escritor.WriteLine("Nombre del Archivo,Tamaño (KB),Fecha de Última Modificación");

    // Información de cada archivo
    foreach (string archivo in archivos)
    {
        FileInfo infoArchivo = new FileInfo(archivo);

        double tamanioKB = infoArchivo.Length / 1024.0;

        escritor.WriteLine($"{infoArchivo.Name},{tamanioKB:F2},{infoArchivo.LastWriteTime}");
    }
}

Console.WriteLine("\nReporte CSV generado correctamente.");
Console.WriteLine($"Se creó el archivo: {rutaCSV}\n");