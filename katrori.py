import tkinter as tk


def main() -> None:
    root = tk.Tk()
    root.title("Katrori - 640x480")
    root.resizable(False, False)

    width, height = 640, 480
    canvas = tk.Canvas(root, width=width, height=height, bg="white")
    canvas.pack()

    # Katror 120x120 i vendosur në qendër të dritares 640x480
    side = 120
    x0 = (width - side) // 2
    y0 = (height - side) // 2
    x1 = x0 + side
    y1 = y0 + side

    canvas.create_rectangle(x0, y0, x1, y1, fill="#2563eb", outline="#111827", width=2)

    root.mainloop()


if __name__ == "__main__":
    main()