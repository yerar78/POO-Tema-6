module com.example.tiendaapp {
    requires javafx.controls;
    requires javafx.fxml;

    requires org.controlsfx.controls;
    requires org.kordamp.ikonli.javafx;
    requires org.kordamp.bootstrapfx.core;
    requires java.desktop;


    exports com.example.tiendaapp.controller.controller;
    opens com.example.tiendaapp.controller.controller to javafx.fxml;
    exports com.example.tiendaapp.controller.entity;
    opens com.example.tiendaapp.controller.entity to javafx.fxml;
}