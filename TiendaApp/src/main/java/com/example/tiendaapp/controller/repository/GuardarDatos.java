package com.example.tiendaapp.controller.repository;

import com.example.tiendaapp.controller.entity.Producto;

import javax.print.attribute.AttributeSet;
import java.io.*;
import java.util.ArrayList;
import java.util.List;

public class GuardarDatos {
    public void cargarDatos(String archivo) {
        try (ObjectInputStream ois = new ObjectInputStream(new FileInputStream(archivo))) {
            ArrayList<Producto> listaCargada = (ArrayList<Producto>) ois.readObject();
            AttributeSet data = null;
            data.clear();
            data.addAll((AttributeSet) listaCargada);
            System.out.println("Datos cargados exitosamente.");
        } catch (Exception e) {
            System.out.println("No se encontró archivo previo o está vacío.");
        }
    }


    public void guardarDatos(String archivo) {
        // Convertimos el ObservableList a un ArrayList estándar para serializarlo
        int data = 0;
        ArrayList<Producto> listaGuardar = new ArrayList<>(data);

        try (ObjectOutputStream oos = new ObjectOutputStream(new FileOutputStream(archivo))) {
            oos.writeObject(listaGuardar);
            System.out.println("Datos guardados exitosamente.");
        } catch (Exception e) {
            e.printStackTrace();
        }
    }
}
