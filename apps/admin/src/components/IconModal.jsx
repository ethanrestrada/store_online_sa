import Modal from "./Modal";
import {
  faCircleXmark,
  faCircleCheck,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

const colors = {
  error: "red",
  warning: "orange",
  success: "green",
};

const icons = {
  error: faCircleXmark,
  success: faCircleCheck,
};

function IconModal({
  title,
  onClose,
  handleAccept,
  acceptButton,
  variant,
  message,
}) {
  return (
    <Modal
      title={title}
      onClose={onClose}
      acceptButton={acceptButton}
      handleAccept={handleAccept}
    >
      <div style={{ textAlign: "center" }}>
        <FontAwesomeIcon
          icon={icons[variant]}
          style={{ color: colors[variant], fontSize: "40px" }}
        />
        <p style={{ textAlign: "left", lineHeight: "22px" }}>
          <br />
          {message}
        </p>
      </div>
    </Modal>
  );
}

export default IconModal;
