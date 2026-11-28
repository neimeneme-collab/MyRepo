from __future__ import annotations

import httpx
from pydantic import BaseModel


class Product(BaseModel):
    id: str
    name: str
    price: float


class CreateProductRequest(BaseModel):
    name: str
    price: float


class ProductsClient:
    """Typed client for the C# API. Schema: contracts/openapi/openapi.json."""

    def __init__(self, base_url: str, client: httpx.Client | None = None) -> None:
        self._base_url = base_url.rstrip("/")
        self._client = client or httpx.Client(timeout=10.0)

    def list_products(self) -> list[Product]:
        response = self._client.get(f"{self._base_url}/products")
        response.raise_for_status()
        return [Product.model_validate(item) for item in response.json()]

    def create_product(self, name: str, price: float) -> Product:
        payload = CreateProductRequest(name=name, price=price)
        response = self._client.post(
            f"{self._base_url}/products",
            json=payload.model_dump(),
        )
        response.raise_for_status()
        return Product.model_validate(response.json())

    def close(self) -> None:
        self._client.close()

    def __enter__(self) -> "ProductsClient":
        return self

    def __exit__(self, *args: object) -> None:
        self.close()
