package com.example.tiendaropa.controller;

import com.example.tiendaropa.entity.Usuario;
import com.example.tiendaropa.repository.ArchivoRepository;
import javafx.fxml.FXML;
import javafx.fxml.FXMLLoader;
import javafx.scene.Scene;
import javafx.scene.control.Alert;
import javafx.scene.control.PasswordField;
import javafx.scene.control.TextField;
import javafx.stage.Stage;
import java.io.IOException;

public class LoginController {
    @FXML
    private TextField txtUsuario;
    @FXML
    private PasswordField txtPassword;

    private final ArchivoRepository repository = new ArchivoRepository();

    @FXML
    private void accionLogin() {
        String user = txtUsuario.getText();
        String pass = txtPassword.getText();

        boolean accesoConcedido = false;
        for (Usuario u : repository.leerUsuarios()) {
            if (u.getUsername().equals(user) && u.getPassword().equals(pass)) {
                accesoConcedido = true;
                break;
            }
        }

        if (accesoConcedido) {
            try {
                Stage stageActual = (Stage) txtUsuario.getScene().getWindow();
                stageActual.close();

                FXMLLoader fxmlLoader = new FXMLLoader(getClass().getResource("/com/example/tiendaropa/tienda.fxml"));
                Scene scene = new Scene(fxmlLoader.load(), 600, 450);
                Stage stageTienda = new Stage();
                stageTienda.setTitle("Sistema de Ventas - Tienda de Ropa");
                stageTienda.setScene(scene);
                stageTienda.show();

            } catch (IOException e) {
                e.printStackTrace();
            }
        } else {
            Alert alert = new Alert(Alert.AlertType.ERROR, "Usuario o Contraseña incorrectos.");
            alert.showAndWait();
        }
    }
}