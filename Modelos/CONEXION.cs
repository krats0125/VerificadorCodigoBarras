using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerificadorCodigosBarra.Modelos
{
    public class CONEXION
    {
        public string ConexionRibiSoft()
        {
            //string servidor = @"SERVIDOR-PC\SQLEXPRESS";
            string servidor = @"SERVIDOR-PC";
            string NombreBaseDatos = "Administrativo";
            string usuario = "sa";
            string contraseña = "abcd.1234";
            string cadena = $"Data Source={servidor};Initial Catalog={NombreBaseDatos};User ID={usuario};Password={contraseña};";

            return cadena;
        }

        public string ConexionAzure()
        {

            string servidor = "";
            string baseDeDatos = "";
            string usuario = "";
            string password = "";
            string conexion = "";

            servidor = "tcp:carlosdbprojects.database.windows.net";
            baseDeDatos = "DBLABODEGAWEB";
            usuario = "krats0125";
            password = "Valentinag11";


            //conexion = @"Driver={SQL Server};Server=" + servidor + ";Database=" + baseDeDatos + ";Uid=" + usuario + ";Pwd=" + password + ";Encrypt=yes;";
            conexion = $"Server = {servidor},1433; Initial Catalog ={baseDeDatos}; Persist Security Info = False; User ID ={usuario}; Password ={password}; MultipleActiveResultSets = True; Encrypt = True; Connection Timeout = 60; ";

            return conexion;
        }

    }
}
