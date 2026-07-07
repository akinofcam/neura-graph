# Resource 11

resource "aws_instance" "resource_11" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-11"
  }
}
