import { supabase } from "./supabase";

export const uploadImage = async (
  file,
  bucketName = "iamges",
  folderName = "productos",
  maxSizeMB = 5
) => {
  if (!(file instanceof File)) {
    throw new Error("Debe proporcionar un archivo de imagen válido.");
  }

  const maxSize = maxSizeMB * 1024 * 1024;
  if (file.size > maxSize) {
    throw new Error(`La imagen no debe superar los ${maxSizeMB} MB.`);
  }

  const fileName = `${folderName}-${Date.now()}`;
  const filePath = `${folderName}/${fileName}`;

  const { error: uploadError } = await supabase.storage
    .from(bucketName)
    .upload(filePath, file);

  if (uploadError) {
    console.error("Error al subir la imagen:", uploadError);
    throw new Error("Error al subir la imagen a Supabase.");
  }

  const { data } = supabase.storage.from(bucketName).getPublicUrl(filePath);
  return data.publicUrl;
};
