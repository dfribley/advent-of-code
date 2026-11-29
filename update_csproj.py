import argparse
from pathlib import Path
from xml.etree.ElementTree import indent, parse, SubElement

def update_csproj(csproj_path: Path):
    if not csproj_path.is_file():
        raise FileNotFoundError(f"Could not find file: {csproj_path}")

    files_to_add = ["sample.txt", "input.txt"]

    tree = parse(csproj_path)
    root = tree.getroot()

    item_group = SubElement(root, "ItemGroup")
    for filename in files_to_add:
        if root.find(f".//None[@Update='{filename}']") is None:
            none_elem = SubElement(item_group, "None", Update=filename)
            copy_elem = SubElement(none_elem, "CopyToOutputDirectory")
            copy_elem.text = "Always"

    indent(tree, space="  ")
    tree.write(csproj_path, encoding="utf-8", xml_declaration=False)

if __name__ == "__main__":
    parser = argparse.ArgumentParser(
        description="Add CopyToOutputDirectory items to a .csproj file."
    )
    parser.add_argument(
        "csproj", type=Path, help="Path to the .csproj file to update"
    )
    args = parser.parse_args()

    update_csproj(args.csproj)
