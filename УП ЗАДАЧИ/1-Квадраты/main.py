from PIL import Image
from pathlib import Path

path1 = Path().joinpath("img").joinpath("task1.bmp")
path2 = Path("img/task2.bmp")
path3 = Path("img/task3.jpg")


def execute_count_square(path: Path) -> int:

    img = Image.open(fp=path).convert(mode="RGB")

    pixels = list(img.getdata())
    threshold = 10

    black_pixel_count = sum(
        1 for r, g, b in pixels
        if r < threshold and g < threshold and b < threshold
    )

    square_area = 400
    avg_effective_area = square_area * 0.85

    count_squares = round(black_pixel_count / avg_effective_area)

    return count_squares


print(execute_count_square(path=path1))
print(execute_count_square(path=path2))
print(execute_count_square(path=path3))
