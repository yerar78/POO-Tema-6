package com.example.tiendaropa.controller;

import com.example.tiendaropa.entity.Prenda;
import com.example.tiendaropa.repository.ArchivoRepository;
import javafx.collections.FXCollections;
import javafx.collections.ObservableList;
import javafx.fxml.FXML;
import javafx.scene.control.Alert;
import javafx.scene.control.Label;
import javafx.scene.control.ListView;

public class TiendaController {
    @FXML private ListView<Prenda> listaHombre;
    @FXML private ListView<Prenda> listaMujer;
    @FXML private ListView<String> listaCarrito;
    @FXML private Label lblTotal;

    private final ArchivoRepository repository = new ArchivoRepository();
    private final ObservableList<String> itemsCarrito = FXCollections.observableArrayList();
    private double sumaTotal = 0.0;

    @FXML
    public void initialize() {
        ObservableList<Prenda> prendasHombre = FXCollections.observableArrayList();
        ObservableList<Prenda> prendasMujer = FXCollections.observableArrayList();

        for (Prenda p : repository.leerInventario()) {
            if (p.getCategoria().equalsIgnoreCase("Hombre")) {
                prendasHombre.add(p);
            } else if (p.getCategoria().equalsIgnoreCase("Mujer")) {
                prendasMujer.add(p);
            }
        }

        listaHombre.setItems(prendasHombre);
        listaMujer.setItems(prendasMujer);
        listaCarrito.setItems(itemsCarrito);
    }

    @FXML
    private void agregarHombre() {
        agregarAlCarrito(listaHombre.getSelectionModel().getSelectedItem());
    }

    @FXML
    private void agregarMujer() {
        agregarAlCarrito(listaMujer.getSelectionModel().getSelectedItem());
    }

    private void agregarAlCarrito(Prenda prenda) {
        if (prenda != null) {
            itemsCarrito.add(prenda.getNombre() + " (" + prenda.getCategoria() + ") - $" + prenda.getPrecio());
            sumaTotal += prenda.getPrecio();
            lblTotal.setText(String.format("%.2f", sumaTotal));
        }
    }

    @FXML
    private void procesarCompra() {
        if (itemsCarrito.isEmpty()) {
            new Alert(Alert.AlertType.WARNING, "El carrito está vacío.").showAndWait();
            return;
        }

        StringBuilder sb = new StringBuilder();
        for (String item : itemsCarrito) {
            sb.append(item).append("\n");
        }

        repository.registrarVenta(sb.toString(), sumaTotal);
        new Alert(Alert.AlertType.INFORMATION, "¡Compra procesada con éxito!").showAndWait();

        itemsCarrito.clear();
        sumaTotal = 0.0;
        lblTotal.setText("0.00");
    }
}