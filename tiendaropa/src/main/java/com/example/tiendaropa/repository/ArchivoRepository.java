package com.example.tiendaropa.repository;

import com.example.tiendaropa.entity.Prenda;
import com.example.tiendaropa.entity.Usuario;
import java.io.*;
import java.util.ArrayList;
import java.util.List;

public class ArchivoRepository {
    private static final String CARPETA = "src/main/resources/datos/";
    private static final String FILE_USUARIOS = CARPETA + "usuarios.txt";
    private static final String FILE_INVENTARIO = CARPETA + "inventario.txt";
    private static final String FILE_VENTAS = CARPETA + "ventas.txt";

    public ArchivoRepository() {
        prepararArchivos();
    }

    private void prepararArchivos() {
        try {
            File folder = new File(CARPETA);
            if (!folder.exists()) folder.mkdirs();

            File fUser = new File(FILE_USUARIOS);
            if (!fUser.exists()) {
                PrintWriter pw = new PrintWriter(new FileWriter(fUser));
                pw.println("admin,1234");
                pw.close();
            }

            File fInv = new File(FILE_INVENTARIO);
            if (!fInv.exists()) {
                PrintWriter pw = new PrintWriter(new FileWriter(fInv));
                pw.println("H01,Camisa Casual,Hombre,25.99,20");
                pw.println("H02,Jeans Slim Fit,Hombre,39.99,15");
                pw.println("M01,Vestido de Noche,Mujer,49.99,10");
                pw.println("M02,Blusa Floral,Mujer,19.99,30");
                pw.close();
            }
        } catch (IOException e) {
            System.err.println("Error al inicializar archivos: " + e.getMessage());
        }
    }

    public List<Usuario> leerUsuarios() {
        List<Usuario> lista = new ArrayList<>();
        try (BufferedReader br = new BufferedReader(new FileReader(FILE_USUARIOS))) {
            String linea;
            while ((linea = br.readLine()) != null) {
                String[] datos = linea.split(",");
                if (datos.length == 2) {
                    lista.add(new Usuario(datos[0], datos[1]));
                }
            }
        } catch (IOException e) { e.printStackTrace(); }
        return lista;
    }

    public List<Prenda> leerInventario() {
        List<Prenda> lista = new ArrayList<>();
        try (BufferedReader br = new BufferedReader(new FileReader(FILE_INVENTARIO))) {
            String linea;
            while ((linea = br.readLine()) != null) {
                String[] d = linea.split(",");
                if (d.length == 5) {
                    lista.add(new Prenda(d[0], d[1], d[2], Double.parseDouble(d[3]), Integer.parseInt(d[4])));
                }
            }
        } catch (IOException e) { e.printStackTrace(); }
        return lista;
    }

    public void registrarVenta(String detalleVenta, double total) {
        try (PrintWriter pw = new PrintWriter(new FileWriter(FILE_VENTAS, true))) {
            pw.println("--- NUEVA COMPRA ---");
            pw.print(detalleVenta);
            pw.println("TOTAL PAGADO: $" + total);
            pw.println("---------------------\n");
        } catch (IOException e) { e.printStackTrace(); }
    }
}