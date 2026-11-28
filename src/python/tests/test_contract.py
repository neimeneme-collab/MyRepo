import json
from pathlib import Path

import pytest

CONTRACT = Path(__file__).resolve().parents[3] / "contracts" / "openapi" / "openapi.json"


@pytest.mark.skipif(not CONTRACT.exists(), reason="openapi.json not generated yet")
def test_products_schema_matches_client() -> None:
    spec = json.loads(CONTRACT.read_text(encoding="utf-8"))
    schemas = spec["components"]["schemas"]

    product = schemas["Product"]
    assert set(product["properties"]) == {"id", "name", "price"}

    request_model = schemas["CreateProductRequest"]
    assert set(request_model["properties"]) == {"name", "price"}
