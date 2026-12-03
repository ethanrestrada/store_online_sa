import frontendConfig from "./admin/eslint.config.js";
import globals from "globals";

export default [
  ...frontendConfig,
  {
    files: ["**/test/**/*.js"],
    languageOptions: { globals: globals.node },
  },
];
