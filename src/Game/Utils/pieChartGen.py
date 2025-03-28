import matplotlib.pyplot as plt
import numpy as np
import os

# Directory to save pie chart images
output_dir = "Content/Art/pieCharts"
os.makedirs(output_dir, exist_ok=True)

# color = "black"
color = "white"

# Generate 10 pie charts: 0% to 100% in 10% increments
for i in range(11):
    percent = i / 10.0
    angle = percent * 360

    fig, ax = plt.subplots(figsize=(1, 1), dpi=32)
    ax.pie(
        [percent, 1 - percent],
        colors=[color, (0, 0, 0, 0)],
        startangle=90,
        counterclock=False,
        wedgeprops={"linewidth": 0}
    )
    ax.set(aspect="equal")
    plt.axis("off")
    file_path = os.path.join(output_dir, f"{color}_pie_{i*10}.png")
    plt.savefig(file_path, transparent=True, bbox_inches='tight', pad_inches=0)
    plt.close(fig)

