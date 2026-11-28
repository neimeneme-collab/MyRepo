def test_package_importable() -> None:
    import company

    assert company is not None
