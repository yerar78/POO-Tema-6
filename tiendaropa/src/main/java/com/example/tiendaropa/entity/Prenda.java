package com.example.tiendaropa.entity;

public class Prenda {
    private String id;
    private String nombre;
    private String categoria;
    private double precio;
    private int stock;

    public Prenda(String id, String nombre, String categoria, double precio, int stock) {
        this.id = id;
        this.nombre = nombre;
        this.categoria = categoria;
        this.precio = precio;
        this.stock = stock;
    }
    public String getId() { return id; }
    public String getNombre() { return nombre; }
    public String getCategoria() { return categoria; }
    public double getPrecio() { return precio; }
    public int getStock() { return stock; }
    public void setStock(int stock) { this.stock = stock; }

    @Override
    public String toString() {
        return nombre + " (" + categoria + ") - $" + precio;
    }
}