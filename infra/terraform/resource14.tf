# Resource 14

resource "aws_instance" "resource_14" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-14"
  }
}
