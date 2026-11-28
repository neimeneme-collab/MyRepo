import json

import httpx

from company.products_client import ProductsClient


def test_client_lists_and_creates() -> None:
    stored: list[dict[str, object]] = []

    def handler(request: httpx.Request) -> httpx.Response:
        if request.method == "POST":
            body = json.loads(request.content)
            product = {"id": "abc", "name": body["name"], "price": body["price"]}
            stored.append(product)
            return httpx.Response(201, json=product)
        return httpx.Response(200, json=stored)

    http = httpx.Client(transport=httpx.MockTransport(handler))
    client = ProductsClient("http://test", http)

    created = client.create_product("Tea", 100.0)

    assert created.id == "abc"
    assert created.name == "Tea"
    assert client.list_products() == [created]
    client.close()
